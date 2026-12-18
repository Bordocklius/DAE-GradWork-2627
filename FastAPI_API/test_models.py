from sqlalchemy import select

from database import SessionLocal

from Models import (
    Player,
    Skill,
    PlayerSkill,
    PlayerSkillHistory
)


def test_models():
    try:
        with SessionLocal() as session:

            statement = select(Player).limit(5)

            players = session.scalars(statement).all()

            print(f"Retrieved {len(players)} players!")

            for player in players:
                print(
                    f"Player ID: {player.player_id}, "
                    f"Username: {player.user_name}"
                )

    except Exception as e:
        print("ORM query failed!")
        print(e)


if __name__ == "__main__":
    test_models()