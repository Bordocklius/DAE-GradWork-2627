from fastapi import FastAPI

app = FastAPI()

@app.get("/api/benchmark/static")
def StaticBenchmark():
    return {"Static response"}