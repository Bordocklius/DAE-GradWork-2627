from __future__ import annotations

from datetime import datetime

from sqlalchemy import Integer, Unicode, Identity
from sqlalchemy.dialects.mssql import DATETIME2
from sqlalchemy.orm import Mapped, mapped_column, relationship

from Db.base import Base

from typing import TYPE_CHECKING
if TYPE_CHECKING:
    from Models.player_skill import PlayerSkill

class Player(Base):
    __tablename__ = "Players"
    __table_args__ = {"schema": "dbo"}

    player_id: Mapped[int] = mapped_column(
        "PlayerId",
        Integer,
        Identity(),
        primary_key=True
    )

    user_name: Mapped[str] = mapped_column(
        "UserName",
        Unicode(50),
        nullable=False
    )

    last_login: Mapped[datetime | None] = mapped_column(
        "LastLogin",
        DATETIME2(),
        nullable=True
    )

    # Navigation properties
    player_skills: Mapped[list["PlayerSkill"]] = relationship(
        "PlayerSkill",
        back_populates="player"
    )