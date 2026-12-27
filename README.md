cd ~/RiderProjects/BooksMSS
cat > README.md <<'EOF'
# BooksMSS

CTIS 465 Microservices Project - Books domain (Book, Author, Genre, BookGenre)

## Team Members
- Abdurrahim Gökdağ
- Efe Deren Yılmaz
- Ahmet Sencer Bulut

## Projects

| Project | Address | Description |
|---------|---------|-------------|
| Books.API | http://localhost:5182/swagger | Books, authors and genres, validates the JWT |
| Users.API | http://localhost:5198/swagger | Users, roles and statuses, generates the JWT |
| Gateway.API | http://localhost:5263 | Single entry point for both APIs (Ocelot) |

The Users service is based on the instructor's UsersMicroservicesCTIS project.

## Test Accounts

| User Name | Password | Role  |
|-----------|----------|-------|
| admin     | admin    | Admin |
| user      | user     | User  |

## How to Run
1. Run Books.API, Users.API and Gateway.API together with their http profiles.
2. Send the user name and password to POST /api/Token of Users.API to get the JWT.
3. Use the jwt value (including "Bearer") in the Authorize window of Swagger.

The databases are included in the repository. Sample data can be reset with
GET /api/SeedDb of Books.API and Users.API.

## Authorization

| Endpoint | Anonymous | User | Admin |
|----------|-----------|------|-------|
| GET /api/Authors | Yes | Yes | Yes |
| GET /api/Books, GET /api/Books/{id} | No | Yes | Yes |
| Other operations of Books and Authors, all operations of Genres | No | No | Yes |
EOF
