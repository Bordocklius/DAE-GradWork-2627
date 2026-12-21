const Fastify = require('fastify');
const swagger = require('@fastify/swagger');
const swaggerUi = require('@fastify/swagger-ui');
const AutoLoad = require('@fastify/autoload');
const path = require('node:path');

require('dotenv').config();

const fastify = Fastify({
    logger: true
});

// Register Swagger
fastify.register(swagger, {
    openapi: {
        info: {
            title: 'API',
            version: '1.0.0'
        }
    }
});

// Register middleware
fastify.register(
    require('./middleware/request_timings')
);

// Register routes
fastify.register(require('./routes/static.routes'), {
  prefix: '/api/benchmark'
});

fastify.register(require('./routes/players.routes'), {
  prefix: '/api/players'
});

// Register Swagger UI
fastify.register(swaggerUi, {
    routePrefix: '/docs'
});

// Start server
const start = async () => {
    try {
        await fastify.listen({
            port: Number(process.env.PORT) || 5000,
            host: '0.0.0.0'
        });

        fastify.log.info(
            `Server running at ${fastify.server.address().port}`
        );

    } catch (error) {
        fastify.log.error(error);
        process.exit(1);
    }
};

start();