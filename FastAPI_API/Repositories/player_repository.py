from sqlalchemy import select
from sqlalchemy.orm import Session, joinedload

from Models.player import Player
from Models.player_skill import PlayerSkill


def get_player_by_id(session: Session, player_id: int) -> Player | None:

    statement = (
        select(Player)
        .options(
            joinedload(Player.player_skills)
            .joinedload(PlayerSkill.skill)
        )
        .where(Player.player_id == player_id)
    )

    return session.scalars(statement).unique().one_or_none()