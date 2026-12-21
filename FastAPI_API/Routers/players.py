from datetime import datetime, timezone
from time import perf_counter_ns

from fastapi import APIRouter, Body, Depends, HTTPException, Request
from fastapi.responses import PlainTextResponse
from requests import session
from sqlalchemy.orm import Session

from Models.player_skill import PlayerSkill
from Models.player_skill_history import PlayerSkillHistory
from database import get_db
from Repositories.player_repository import get_player_by_id
from Repositories.player_skills_repository import get_player_skill_by_id, create_player_skill, save_player_skill
from Repositories.skills_repository import get_skill_by_id
from Repositories.player_skill_histories_repository import create_player_skill_history
from DTOs.dtos import PlayerStatsDTO, PlayerSkillDTO


router = APIRouter()


@router.get(
    "/players/{player_id}/skills",
    response_model=PlayerStatsDTO,
    response_model_by_alias=True
)
def get_player_skills(
    player_id: int,
    request: Request,
    session: Session = Depends(get_db)
):
    # Measure database operation
    start = perf_counter_ns()

    player = get_player_by_id(session, player_id)

    end = perf_counter_ns()

    db_duration_ms = (end - start) / 1_000_000

    # Store measurement for middleware
    request.state.db_timings = [("db_player", db_duration_ms)]

    # Check if player exists
    if player is None:
        raise HTTPException(
            status_code=404,
            detail="Player not found"
        )

    # Check if player has skills
    if not player.player_skills:
        return PlainTextResponse(
            "This player has no skills",
            status_code=404
        )

    # Convert PlayerSkill entities to DTOs
    player_skills = [
        PlayerSkillDTO(
            player_id=skill.player_id,
            username=player.user_name,
            skill_id=skill.skill_id,
            skill_name=skill.skill.skill_name if skill.skill else None,
            current_level=skill.current_level,
            current_xp=skill.current_xp,
            xp_for_next_level=skill.xp_for_next_level
        )
        for skill in player.player_skills
    ]

    # Construct player DTO
    return PlayerStatsDTO(
        player_id=player.player_id,
        username=player.user_name,
        player_skills=player_skills
    )

@router.get("/players/{player_id}/skills/{skill_id}")
def get_player_skill(
    player_id: int, 
    skill_id: int,
    request: Request,
    session: Session = Depends(get_db)
):
    # measure get player db operation
    start = perf_counter_ns()
    player = get_player_by_id(session, player_id)
    end = perf_counter_ns()
    db_duration_ms = (end - start) / 1_000_000
    
    # Store measurement for middleware
    request.state.db_timings = [("db_player", db_duration_ms)]

    # Check if player exists
    if player is None:
        raise HTTPException(
            status_code=404,
            detail="Player not found"
        )

    # Measure get player skill db operation
    start = perf_counter_ns()
    player_skill = get_player_skill_by_id(session, player_id, skill_id)
    end = perf_counter_ns()
    db_duration_ms = (end - start) / 1_000_000
    request.state.db_timings.append(("db_playerSkill", db_duration_ms))

    if player_skill is None:
        raise HTTPException(
            status_code=404,
            detail="Player does not have associated skill"
        )

    player_skill = PlayerSkillDTO(
        player_id=player_skill.player_id,
        username=player.user_name,
        skill_id=player_skill.skill_id,
        skill_name=player_skill.skill.skill_name if player_skill.skill else None,
        current_level=player_skill.current_level,
        current_xp=player_skill.current_xp,
        xp_for_next_level=player_skill.xp_for_next_level
    )

    return player_skill

@router.post("/players/{player_id}/skills/{skill_id}")
def update_player_skill(
    player_id: int,
    skill_id: int,
    request: Request,
    xp_gained: int = Body(),
    session: Session = Depends(get_db)
):
    # measure get player db operation
    start = perf_counter_ns()
    player = get_player_by_id(session, player_id)
    end = perf_counter_ns()
    db_duration_ms = (end - start) / 1_000_000
    
    # Store measurement for middleware
    request.state.db_timings = [("db_player", db_duration_ms)]
    # Check if player exists
    if player is None:
        raise HTTPException(
            status_code=404,
            detail="Player not found"
        )

    # Measure get player skill db operation
    start = perf_counter_ns()
    player_skill = get_player_skill_by_id(session, player_id, skill_id)
    end = perf_counter_ns()
    db_duration_ms = (end - start) / 1_000_000
    request.state.db_timings.append(("db_playerSkill", db_duration_ms))

    # Measure get skill db operation
    start = perf_counter_ns()
    skill = get_skill_by_id(session, skill_id)
    end = perf_counter_ns() 
    db_duration_ms = (end - start) / 1_000_000
    request.state.db_timings.append(("db_skill", db_duration_ms))    


    if player_skill is None:
        player_skill = PlayerSkill(
            player_id=player_id,
            skill_id=skill_id,
            current_level=1,
            current_xp=xp_gained,
            xp_for_next_level=skill.xp_per_level
        )

        start = perf_counter_ns()
        create_player_skill(session, player_skill)
        end = perf_counter_ns()
        db_duration_ms = (end - start) / 1_000_000
        request.state.db_timings.append(("db_playerSkillCreate", db_duration_ms))

    else:
        player_skill.current_xp += xp_gained

        if(player_skill.current_xp >= player_skill.xp_for_next_level):
            player_skill.current_level += 1
            player_skill.xp_for_next_level += skill.xp_per_level

        start = perf_counter_ns()
        save_player_skill(session, player_skill)
        end = perf_counter_ns()
        db_duration_ms = (end - start) / 1_000_000
        request.state.db_timings.append(("db_playerSkillUpdate", db_duration_ms))

    player_skill_history = PlayerSkillHistory(
        player_skill_id=player_skill.player_skill_id,
        gained_xp=xp_gained,
        occurred_at=datetime.now(timezone.utc)
    )

    start = perf_counter_ns()
    create_player_skill_history(session, player_skill_history)
    end = perf_counter_ns()
    db_duration_ms = (end - start) / 1_000_000
    request.state.db_timings.append(("db_playerSkillHistory", db_duration_ms))

    player_skill_dto = PlayerSkillDTO(
        player_id=player_skill.player_id,
        username=player.user_name,
        skill_id=player_skill.skill_id,
        skill_name=player_skill.skill.skill_name if player_skill.skill else None,
        current_level=player_skill.current_level,
        current_xp=player_skill.current_xp,
        xp_for_next_level=player_skill.xp_for_next_level
    )

    return player_skill_dto

        
            


    

    