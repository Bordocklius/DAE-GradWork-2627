const staticController = require('../controllers/static.controller');

async function routes(fastify, opts) {
  fastify.get('/static', staticController.getStaticResponse);
};

module.exports = routes;