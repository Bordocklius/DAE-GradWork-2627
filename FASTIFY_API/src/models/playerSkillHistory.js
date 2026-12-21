const {Sequelize, DataTypes} = require('sequelize');

module.exports = (sequelize) => sequelize.define(
    'PlayerSkillHistory',
    {
        playerSkillHistoryId: {
            type: DataTypes.INTEGER,
            primaryKey: true,
            autoIncrement: true,
            field: 'PlayerSkillHistoryId'
        },
        playerSkillId: {
            type: DataTypes.INTEGER,
            allowNull: false,
            field: 'PlayerSkillId'
        },
        gainedXp: {
            type: DataTypes.INTEGER,
            allowNull: false,
            field: 'GainedXp'
        },
        occuredAt: {
            type: DataTypes.DATE,
            allowNull: false,
            field: 'OccuredAt'
        }
    },
    {
        tableName: 'PlayerSkillHistory',
        timestamps: false,
        schema: 'dbo'
    }
);