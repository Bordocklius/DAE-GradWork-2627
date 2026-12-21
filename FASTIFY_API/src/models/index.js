const { sequelize } = require('../database');

const Player = require('./player')(sequelize);
const Skill = require('./skill')(sequelize);
const PlayerSkill = require('./playerSkill')(sequelize);
const PlayerSkillHistory = require('./playerSkillHistory')(sequelize);

// Player -> PlayerSkill
Player.hasMany(PlayerSkill, {
    foreignKey: 'playerId',
    as: 'playerSkills'
});

PlayerSkill.belongsTo(Player, {
    foreignKey: 'playerId',
    as: 'player'
});

// PlayerSkill -> Skill
PlayerSkill.belongsTo(Skill, {
    foreignKey: 'skillId',
    as: 'skill'
});

// PlayerSkill -> PlayerSkillHistory
PlayerSkill.hasMany(PlayerSkillHistory, {
    foreignKey: 'playerSkillId',
    as: 'playerSkillHistories'
});

PlayerSkillHistory.belongsTo(PlayerSkill, {
    foreignKey: 'playerSkillId',
    as: 'playerSkill'
});

module.exports = {
    sequelize,
    Player,
    Skill,
    PlayerSkill,
    PlayerSkillHistory
};