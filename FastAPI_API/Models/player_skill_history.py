from __future__ import annotations

from datetime import datetime

from sqlalchemy import Integer, Identity, ForeignKey
from sqlalchemy.dialects.mssql import DATETIME2
from sqlalchemy.orm import Mapped, mapped_column, relationship

from Db.base import Base
from typing import TYPE_CHECKING
if TYPE_CHECKING:
    from Models.player_skill import PlayerSkill


class PlayerSkillHistory(Base):
    __tablename__ = "PlayerSkillHistories"
    __table_args__ = {"schema": "dbo"}

    id: Mapped[int] = mapped_column(
        "ID",
        Integer,
        Identity(),
        primary_key=True
    )

    player_skill_id: Mapped[int] = mapped_column(
        "PlayerSkillId",
        Integer,
        ForeignKey("dbo.PlayerSkills.PlayerSkillId"),
        nullable=False
    )

    gained_xp: Mapped[int] = mapped_column(
        "GainedXP",
        Integer,
        nullable=False
    )

    occurred_at: Mapped[datetime] = mapped_column(
        "OccurredAt",
        DATETIME2(),
        nullable=False
    )

    # Navigation property
    player_skill: Mapped[PlayerSkill] = relationship(
        back_populates="player_skill_histories"
    )