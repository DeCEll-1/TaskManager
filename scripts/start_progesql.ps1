Set-Location ..

$containerName = "gorev-yoneticisi-db"
$exists = docker ps -a --filter "name=^/$containerName$" --format "{{.Names}}"

if ($exists -eq $containerName) {
    Write-Host "Container exists. Starting $containerName..."
    docker start $containerName
} else {
    Write-Host "Container not found. Creating and starting $containerName..."
    docker run --name $containerName -e POSTGRES_USER=postgres -e POSTGRES_PASSWORD=dev_password -e POSTGRES_DB=task_manager -p 5432:5432 -d postgres:17
}