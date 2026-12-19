from sqlalchemy import select
from sqlalchemy.orm import Session, joinedload

from Models.player_skill_history import PlayerSkillHistory

def create_player_skill_history(session: Session, player_skill_history: PlayerSkillHistory):
    session.add(player_skill_history)
    session.commit()
    session.refresh(player_skill_history)