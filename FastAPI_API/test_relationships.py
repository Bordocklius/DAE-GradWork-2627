from sqlalchemy import select
from sqlalchemy.orm import joinedload

from database import SessionLocal

from Models.player import Player
from Models.player_skill import PlayerSkill
from Models.skill import Skill
from Models.player_skill_history import PlayerSkillHistory


def test_player_relationships(player_id: int):

    with SessionLocal() as session:

        statement = (
            select(Player)
            .options(
                joinedload(Player.player_skills)
                    .joinedload(PlayerSkill.skill)
            )
            .where(Player.player_id == player_id)
        )

        player = session.scalars(statement).unique().one_or_none()

        if player is None:
            print("Player not found!")
            return

        print(f"Player: {player.user_name}")
        print(f"Player ID: {player.player_id}")
        print(f"Number of skills: {len(player.player_skills)}")

        for player_skill in player.player_skills:
            print(
                f"Skill: {player_skill.skill.skill_name}, "
                f"Level: {player_skill.current_level}, "
                f"XP: {player_skill.current_xp}, "
                f"Next level: {player_skill.xp_for_next_level}"
            )


if __name__ == "__main__":
    test_player_relationships(1)