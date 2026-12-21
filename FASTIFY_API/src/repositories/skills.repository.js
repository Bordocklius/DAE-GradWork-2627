const {
    Skill
} = require('../models');

async function getSkillById(skillId) {
    return await Skill.findByPk(skillId);
}

module.exports = {
    getSkillById
};