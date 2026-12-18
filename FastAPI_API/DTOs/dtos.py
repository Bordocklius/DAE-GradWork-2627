from pydantic import BaseModel, ConfigDict, Field

class PlayerSkillDTO(BaseModel):
    model_config = ConfigDict(populate_by_name=True)

    player_id: int = Field(default=None, alias="PlayerId")
    username: str = Field(default=None, alias="UserName")
    skill_id: int = Field(alias="SkillId")
    skill_name: str = Field(alias="SkillName")
    current_level: int = Field(alias="CurrentLevel")
    current_xp: int = Field(alias="CurrentXP")
    xp_for_next_level: int = Field(alias="XPForNextLevel")


class PlayerStatsDTO(BaseModel):
    model_config = ConfigDict(populate_by_name=True)

    player_id: int = Field(alias="PlayerId")
    username: str = Field(alias="UserName")
    player_skills: list[PlayerSkillDTO] = Field(alias="playerSkills")
