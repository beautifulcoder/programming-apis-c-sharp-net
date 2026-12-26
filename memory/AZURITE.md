# Shared Azurite container

The local Azure Storage examples in this repository share one Azurite
container. It exposes Blob, Queue, and Table Storage on `127.0.0.1` ports
10000, 10001, and 10002, respectively.

Start the existing container with Docker running:

```powershell
docker start programming-apis-azurite
```

If it has not been created yet, create it once and start it:

```powershell
docker create --name programming-apis-azurite `
  -p 127.0.0.1:10000:10000 -p 127.0.0.1:10001:10001 `
  -p 127.0.0.1:10002:10002 mcr.microsoft.com/azure-storage/azurite:latest `
  azurite --blobHost 0.0.0.0 --queueHost 0.0.0.0 --tableHost 0.0.0.0
docker start programming-apis-azurite
```

Stop the container when finished using the local storage examples:

```powershell
docker stop programming-apis-azurite
```

Stopping and restarting preserves its local storage; removing its anonymous
volume deletes that storage. The container and its volume were removed during
cleanup; recreate the container using the command above when needed.
Chapter 7 uses `UseDevelopmentStorage=true` for Durable
Functions. The Chapter 8 Table Storage samples also use this connection string
by default; see [Chapter 8](CHAPTER-08.md).
