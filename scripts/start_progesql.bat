cd ..
docker run --name gorev-yoneticisi-db -e POSTGRES_USER=postgres -e POSTGRES_PASSWORD=dev_password -e POSTGRES_DB=task_manager -p 5432:5432 -d postgres:17
pause