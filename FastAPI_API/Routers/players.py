from time import perf_counter_ns

from fastapi import APIRouter, Depends, HTTPException, Request
from fastapi.responses import PlainTextResponse
from sqlalchemy.orm import Session

from database import get_db
from Repositories.player_repository import get_player_by_id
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
    request.state.db_timings = [
        ("db_player", db_duration_ms)
    ]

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