---
date: "2026-12-15"
tags:
---
---
## Version 1 — Baseline
**Commit:**  
**Date:**
### 1. Methods under profiling

#### 1.1. CreateChunksAndMeshes
- **Class:** WorldManager
- **Purpose:** Создание и чанка и его меша
- **Description:** Берет вектора чанков для создания и передает это классу ChunkStorage, он создает чанки и вокселей воздуха. Дальше эти-же чанки TerrainGenerator наполняет типами вокселей из шума, после ChunkMesher строит из чанка меш и дальше ChunkRender создает объект на сцене
- **Metrics:** Время выполнения - ?, количество вызовов - 1.
#### 1.2. [MethodName]
- **Class:**
- **Purpose:**
- **Description:**
- **Metrics:**
#### 1.3. [MethodName]
- **Class:**
- **Purpose:**
- **Description:**
- **Metrics:**
### 2. Test conditions
- CPU:
- RAM:
- Build configuration:
- Chunk size:
- Number of chunks:
- Test repetitions:
### 3. Results

| Method   | Average (ms) | Min (ms) | Max (ms) | Allocated memory |
| -------- | ------------ | -------- | -------- | ---------------- |
| Method 1 |              |          |          |                  |
| Method 2 |              |          |          |                  |
| Method 3 |              |          |          |                  |

### 4. Conclusions
- Bottlenecks:
- Observations:
- Potential improvements:
---
## Version 2 — Optimization

**Commit:**  
**Date:**

### Changes

### Results

|Method|Average (ms)|Min (ms)|Max (ms)|Allocated memory|
|---|---|---|---|---|
|Method 1|||||
|Method 2|||||
|Method 3|||||

### Conclusions

---
## Version 3 — Multithreading

**Commit:**  
**Date:**

### Changes

### Results

|Method|Average (ms)|Min (ms)|Max (ms)|Allocated memory|
|---|---|---|---|---|
|Method 1|||||
|Method 2|||||
|Method 3|||||

### Conclusions

---
## Final Comparison

|Metric|V1|V2|V3|
|---|---|---|---|
|Total generation time||||
|Average chunk time||||
|Throughput (chunks/sec)||||
|Allocated memory||||

---