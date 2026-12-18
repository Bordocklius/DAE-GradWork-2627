from __future__ import annotations

from sqlalchemy import Integer, Identity, ForeignKey, Index
from sqlalchemy.orm import Mapped, mapped_column, relationship

from Db.base import Base
from typing import TYPE_CHECKING
if TYPE_CHECKING:
    from Models.player import Player
    from Models.skill import Skill
    from Models.player_skill_history import PlayerSkillHistory

class PlayerSkill(Base):
    __tablename__ = "PlayerSkills"
    __table_args__ = (
        Index(
            "IX_PlayerSkills_PlayerId_SkillId",
            "PlayerId",
            "SkillId",
            unique=True
        ),
        {"schema": "dbo"}
    )

    player_skill_id: Mapped[int] = mapped_column(
        "PlayerSkillId",
        Integer,
        Identity(),
        primary_key=True
    )

    player_id: Mapped[int] = mapped_column(
        "PlayerId",
        Integer,
        ForeignKey("dbo.Players.PlayerId"),
        nullable=False
    )

    skill_id: Mapped[int] = mapped_column(
        "SkillId",
        Integer,
        ForeignKey("dbo.Skills.SkillId"),
        nullable=False
    )

    current_level: Mapped[int] = mapped_column(
        "CurrentLevel",
        Integer,
        nullable=False
    )

    current_xp: Mapped[int] = mapped_column(
        "CurrentXP",
        Integer,
        nullable=False
    )

    xp_for_next_level: Mapped[int] = mapped_column(
        "XPForNextLevel",
        Integer,
        nullable=False
    )

    # Navigation properties
    player: Mapped["Player"] = relationship(
        "Player",
        back_populates="player_skills"
    )

    skill: Mapped["Skill"] = relationship("Skill")

    player_skill_histories: Mapped[list["PlayerSkillHistory"]] = relationship(
        "PlayerSkillHistory",
        back_populates="player_skill"
    )