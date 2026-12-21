const playerController = require('../controllers/players.controller');

async function routes(fastify, opts) {
    fastify.get('/:player_id/skills', playerController.getPlayerSkills);
    fastify.get('/:player_id/skills/:skill_id', playerController.getPlayerSkill);
    fastify.post(
        '/:player_id/skills/:skill_id', 
        {
            schema: {                
                body: {
                    type: 'integer',
                    minimum: 1
                }
            }
        }, 
        playerController.updatePlayerSkill);
}

module.exports = routes;