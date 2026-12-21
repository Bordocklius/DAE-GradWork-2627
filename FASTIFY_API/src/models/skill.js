const {Sequelize, DataTypes} = require('sequelize');

module.exports = (sequelize) => sequelize.define(
    'Skill', 
    {
        skillId: {
            type: DataTypes.INTEGER,
            primaryKey: true,
            autoIncrement: true,
            field: 'SkillId'
        },
        skillName: {
            type: DataTypes.STRING(50),
            allowNull: false,
            field: 'SkillName'
        },
        maxLevel: {
            type: DataTypes.INTEGER,
            allowNull: false,
            field: 'MaxLevel'
        },
        xpPerLevel: {
            type: DataTypes.INTEGER,
            allowNull: false,
            field: 'XpPerLevel'
        }
    },
    {
        tableName: 'Skills',
        timestamps: false,
        schema: 'dbo'
    }
);