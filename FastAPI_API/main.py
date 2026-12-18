from fastapi import FastAPI
from Routers.players import router as players_router
from time import perf_counter_ns
from fastapi import Request

app = FastAPI()

@app.middleware("http")
async def add_server_timing(request: Request, call_next):

    start = perf_counter_ns()

    response = await call_next(request)

    end = perf_counter_ns()

    app_duration_ms = (end - start) / 1_000_000

    metrics = [
        f"app_dur={app_duration_ms:.3f}"
    ]

    db_timings = getattr(request.state, "db_timings", [])

    for name, duration in db_timings:
        metrics.append(f"{name}_dur={duration:.3f}")

    response.headers["Server-Timing"] = "; ".join(metrics)

    return response

app.include_router(players_router, prefix="/api")

@app.get("/api/benchmark/static")
def StaticBenchmark():
    return {"Static response"}
