from sqlalchemy import select
from sqlalchemy.orm import Session, joinedload

from Models.skill import Skill

def get_skill_by_id(session: Session, skill_id: int) -> Skill | None:
    statement = (
        select(Skill)
        .where(Skill.skill_id == skill_id)
    )

    return session.scalars(statement).unique().one_or_none()