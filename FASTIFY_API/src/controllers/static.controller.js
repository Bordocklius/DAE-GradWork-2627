async function getStaticResponse(request, reply) {
    try {
        reply.send("Static response");
    }
    catch (error) {
        reply.status(500).send(error);
    }
}

module.exports = { getStaticResponse };