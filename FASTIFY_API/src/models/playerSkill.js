const {Sequelize, DataTypes} = require('sequelize');

module.exports = (sequelize) => sequelize.define(
    'PlayerSkill', 
    {
        playerSkillId: {
            type: DataTypes.INTEGER,
            primaryKey: true,
            autoIncrement: true,
            field: 'PlayerSkillId'
        },
        playerId: {
            type: DataTypes.INTEGER,
            allowNull: false,
            field: 'PlayerId'
        },
        skillId: {
            type: DataTypes.INTEGER,
            allowNull: false,
            field: 'SkillId'
        },
        currentLevel: {
            type: DataTypes.INTEGER,
            allowNull: false,
            field: 'CurrentLevel'
        },
        currentXp: {
            type: DataTypes.INTEGER,
            allowNull: false,
            field: 'CurrentXp'
        },
        xpForNextLevel: {
            type: DataTypes.INTEGER,
            allowNull: false,
            field: 'XpForNextLevel'
        }
    },
    {
        tableName: 'PlayerSkills',
        timestamps: false,
        schema: 'dbo'
    }
);