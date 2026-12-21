const fp = require('fastify-plugin');

async function requestTiming(fastify) {

    fastify.addHook('onRequest', async (request, reply) => {
        request.startTime = process.hrtime.bigint();
    });

    fastify.addHook('onRequest', async (request, reply) => {
        request.startTime = process.hrtime.bigint();
        request.dbTimings = [];
    });

    fastify.addHook('onSend', async (request, reply, payload) => {

        const endTime = process.hrtime.bigint();

        const durationMs =
            Number(endTime - request.startTime) / 1_000_000;

        reply.header(
            'Server-Timing',
            `app_dur=${durationMs.toFixed(3)}`
        );

        return payload;
    });
}

module.exports = fp(requestTiming);