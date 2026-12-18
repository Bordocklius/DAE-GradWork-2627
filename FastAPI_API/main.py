from fastapi import FastAPI

app = FastAPI()

@app.get("/api/benchmark/static")
def StaticBenchmark():
    return {"Static response"}

@app.get("/api/players/{player_id}/skills")
def GetPlayerSkills(player_id: int):
    # Placeholder for actual logic to retrieve player skills
    return {"player_id": player_id, "skills": ["skill1", "skill2", "skill3"]}