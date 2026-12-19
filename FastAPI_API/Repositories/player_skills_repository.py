from sqlalchemy import select
from sqlalchemy.orm import Session, joinedload

from Models.player import Player
from Models.player_skill import PlayerSkill

def get_player_skill_by_id(session: Session, player_id: int, skill_id:int) -> PlayerSkill | None:
    statement = (
        select(PlayerSkill)
        .options(
            joinedload(PlayerSkill.skill)
        )
        .where(
            PlayerSkill.player_id == player_id,
            PlayerSkill.skill_id == skill_id
        )
    )

    return session.scalars(statement).unique().one_or_none()

def create_player_skill(session: Session, player_skill: PlayerSkill):
    session.add(player_skill)
    session.commit()
    session.refresh(player_skill)

def save_player_skill(session: Session, player_skill: PlayerSkill):
    session.commit()
    session.refresh(player_skill)