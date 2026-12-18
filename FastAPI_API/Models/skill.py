from sqlalchemy import Integer, Unicode, Identity
from sqlalchemy.orm import Mapped, mapped_column

from Db.base import Base

class Skill(Base):
    __tablename__ = "Skills"
    __table_args__ = {"schema": "dbo"}

    skill_id: Mapped[int] = mapped_column(
        "SkillId",
        Integer,
        Identity(),
        primary_key=True
    )

    skill_name: Mapped[str] = mapped_column(
        "SkillName",
        Unicode(50),
        nullable=False
    )

    max_level: Mapped[int] = mapped_column(
        "MaxLevel",
        Integer,
        nullable=False
    )

    xp_per_level: Mapped[int] = mapped_column(
        "XPPerLevel",
        Integer,
        nullable=False
    )