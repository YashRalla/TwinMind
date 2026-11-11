from fastapi import FastAPI

app = FastAPI(title="TwinMind AI Engine", version="1.0")

@app.get("/health")
async def health_check():
    return {"status": "AI Engine is running"}
