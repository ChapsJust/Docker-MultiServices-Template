# Docker Project: Services avec .NET, PostgreSQL et Redis

## 🏗️ Architecture

TaskFlow utilise une architecture microservices avec les composants suivants:

```
┌─────────────┐
│   Client    │
└──────┬──────┘
       │
       ▼
┌─────────────┐
│    NGINX    │ (Reverse Proxy - Port 80)
└──────┬──────┘
       │
       ▼
┌─────────────┐
│ API Gateway │ (YARP - Port 5015)
└──────┬──────┘
       │
       ├──────────────┬──────────────┐
       ▼              ▼              ▼
┌────────────┐ ┌────────────┐ ┌──────────┐
│   User     │ │    Task    │ │  Redis   │
│  Service   │ │  Service   │ │  Cache   │
│ (Port 5159)│ │ (Port 5023)│ │(Port 6379)
└─────┬──────┘ └─────┬──────┘ └────┬─────┘
      │              │               │
      ▼              ▼               ▼
┌──────────┐   ┌──────────┐   ┌──────────┐
│ User DB  │   │ Task DB  │   │  Redis   │
│(Port 5432)│   │(Port 5433)│   │  Memory  │
└──────────┘   └──────────┘   └──────────┘
```

### Composants

- **NGINX**: Reverse proxy pour router les requêtes
- **API Gateway**: Point d'entrée unique utilisant YARP 
- **UserService**: Gestion des utilisateurs avec cache Redis
- **TaskService**: Gestion des tâches
- **PostgreSQL**: Base de données relationnelle 
- **Redis**: Cache en mémoire pour améliorer les performances

## Prérequis

Avant de commencer, assure-toi d'avoir installé:

- [Docker](https://docs.docker.com/get-docker/) (version 20.10+)
- [Docker Compose](https://docs.docker.com/compose/install/) (version 2.0+)
- [.NET SDK 10](https://dotnet.microsoft.com/download) (optionnel, pour dev local)

## 🚀 Installation

### 1. Cloner le projet

```bash
git clone https://github.com/ChapsJust/Docker-MultiServices-Template.git
cd TaskFlow
```

### 2. Démarrer l'application

```bash
# Construire et démarrer tous les services
docker-compose up --build -d

# Voir les logs en temps réel
docker-compose logs -f

# Vérifier que tous les conteneurs sont en cours d'exécution
docker-compose ps
```

### 3. Vérifier le démarrage

L'application sera disponible après quelques secondes. Les services démarrent dans cet ordre:
1. Bases de données (PostgreSQL)
2. Redis
3. Microservices (User & Task)
4. API Gateway
5. NGINX

Tous les services ont des health checks pour assurer un démarrage propre.

## 💻 Utilisation

### Accès aux services

- **Application principale**: http://localhost
- **API Gateway direct**: http://localhost:5015
- **UserService direct**: http://localhost:5159
- **TaskService direct**: http://localhost:5023

### Endpoints disponibles

#### Via NGINX (recommandé)

```bash
# Health check
curl http://localhost/health

# Utilisateurs
curl http://localhost/api/users
curl http://localhost/api/users/1

# Tâches
curl http://localhost/api/tasks
curl http://localhost/api/tasks/1
```

### Exemples de requêtes

#### Créer un utilisateur

```bash
curl -X POST http://localhost/api/users \
  -H "Content-Type: application/json" \
  -d '{
    "username": "john_doe",
    "email": "john@example.com",
    "passwordHash": "hashed_password_here"
  }'
```

#### Créer une tâche

```bash
curl -X POST http://localhost/api/tasks \
  -H "Content-Type: application/json" \
  -d '{
    "title": "Compléter le README",
    "description": "Ajouter des exemples et de la documentation"
  }'
```

#### Lister les utilisateurs

```bash
curl http://localhost/api/users
```

#### Lister les tâches

```bash
curl http://localhost/api/tasks
```

#### Supprimer un utilisateur

```bash
curl -X DELETE http://localhost/api/users/1
```

#### Supprimer une tâche

```bash
curl -X DELETE http://localhost/api/tasks/1
```


### Tester les services

```bash
# Health check de tous les services
curl http://localhost/health
curl http://localhost:5015/health
curl http://localhost:5159/health
curl http://localhost:5023/health

# Test complet de l'API
# 1. Créer un utilisateur
curl -X POST http://localhost/api/users \
  -H "Content-Type: application/json" \
  -d '{"username": "test", "email": "test@test.com", "passwordHash": "test123"}'

# 2. Lister les utilisateurs (devrait être mis en cache)
curl http://localhost/api/users

# 3. Créer une tâche
curl -X POST http://localhost/api/tasks \
  -H "Content-Type: application/json" \
  -d '{"title": "Test Task", "description": "This is a test"}'

# 4. Lister les tâches
curl http://localhost/api/tasks
```

## 📡 API Endpoints

### UserService (via /api/users)

| Méthode | Endpoint | Description | Body |
|---------|----------|-------------|------|
| GET | `/api/users` | Liste tous les utilisateurs (avec cache Redis) | - |
| GET | `/api/users/{id}` | Récupère un utilisateur par ID | - |
| POST | `/api/users` | Crée un nouvel utilisateur | `{"username": "string", "email": "string", "passwordHash": "string"}` |
| DELETE | `/api/users/{id}` | Supprime un utilisateur | - |

**Note**: Le cache Redis expire après 30 secondes et est invalidé lors de la création/suppression.

### TaskService (via /api/tasks)

| Méthode | Endpoint | Description | Body |
|---------|----------|-------------|------|
| GET | `/api/tasks` | Liste toutes les tâches | - |
| GET | `/api/tasks/{id}` | Récupère une tâche par ID | - |
| POST | `/api/tasks` | Crée une nouvelle tâche | `{"title": "string", "description": "string"}` |
| DELETE | `/api/tasks/{id}` | Supprime une tâche | - |

## 🔧 Commandes utiles

### Docker Compose

```bash
# Démarrer l'application
docker-compose up -d

# Arrêter l'application
docker-compose down

# Arrêter et supprimer les volumes (⚠️ efface les données)
docker-compose down -v

# Reconstruire les images
docker-compose build

# Voir les logs
docker-compose logs -f                    # Tous les services
docker-compose logs -f user-service       # Un service spécifique

# Redémarrer un service
docker-compose restart user-service

# Voir le statut
docker-compose ps

# Exécuter une commande dans un conteneur
docker-compose exec user-service bash
```

### Base de données

```bash
# Se connecter à la DB UserService
docker exec -it taskflow-user-db psql -U userservice -d userdb

# Se connecter à la DB TaskService
docker exec -it taskflow-task-db psql -U taskservice -d taskdb

# Dans psql:
\dt                     # Liste les tables
\d users                # Décrit la table users
SELECT * FROM users;    # Query
\q                      # Quitter
```

### Redis

```bash
# Se connecter au CLI Redis
docker exec -it taskflow-redis redis-cli

# Commandes utiles:
PING                    # Test de connexion
KEYS *                  # Liste toutes les clés
GET users:all           # Récupère une valeur
DEL users:all           # Supprime une clé
FLUSHALL                # Vide tout le cache
DBSIZE                  # Nombre de clés
INFO                    # Informations sur Redis
MONITOR                 # Surveille les commandes en temps réel
```

## 🐛 Dépannage

### Les services ne démarrent pas

```bash
# Vérifier les logs
docker-compose logs

# Vérifier les conteneurs
docker-compose ps

# Redémarrer proprement
docker-compose down
docker-compose up --build
```

### Erreur de connexion à la base de données

Les services utilisent des health checks pour attendre que les DB soient prêtes. Si tu as des erreurs:

```bash
# Vérifier que les DB sont en cours d'exécution
docker-compose ps user-db task-db

# Voir les logs des DB
docker-compose logs user-db
docker-compose logs task-db

# Recréer les volumes si nécessaire (⚠️ efface les données)
docker-compose down -v
docker-compose up -d
```

### Redis ne fonctionne pas

```bash
# Vérifier Redis
docker-compose ps redis
docker-compose logs redis

# Tester la connexion
docker exec taskflow-redis redis-cli ping

# Lancer le script de test
./test-redis.sh
```

### Port déjà utilisé

Si un port est déjà utilisé sur ta machine:

```bash
# Trouver quel processus utilise le port (ex: 80)
lsof -i :80              # macOS/Linux
netstat -ano | findstr :80  # Windows

# Modifier les ports dans docker-compose.yml
# Par exemple, changer "80:80" en "8080:80" pour NGINX
```

### Problèmes de performance

```bash
# Vérifier l'utilisation des ressources
docker stats

# Si le cache Redis ne fonctionne pas, vérifier:
docker exec taskflow-redis redis-cli KEYS "*"
docker-compose logs user-service
```

### Réinitialiser complètement l'application

```bash
# Arrêter et supprimer tout
docker-compose down -v

# Supprimer les images
docker-compose down --rmi all

# Nettoyer Docker
docker system prune -a

# Redémarrer proprement
docker-compose up --build -d
```

## Sécurité

⚠️ **Important**: Ce projet est à des fins éducatives. Pour la production:

- Change tous les mots de passe dans `docker-compose.yml`
- Utilise des variables d'environnement avec `.env`
- Active HTTPS/TLS
- Implémente une vraie authentification JWT
- Hash les mots de passe correctement (bcrypt, Argon2)
- Configure des limites de taux (rate limiting)
- Active les logs de sécurité
- Utilise des secrets Docker pour les données sensibles

## 📝 Développement local

Si tu veux développer sans Docker:

```bash
# Démarrer uniquement les DB et Redis
docker-compose up -d user-db task-db redis

# Configurer les variables d'environnement
export DB_HOST=localhost
export DB_NAME=userdb
export DB_USER=userservice
export DB_PASSWORD=userpass123
export REDIS_HOST=localhost
export REDIS_PORT=6379

# Lancer un service
cd services/UserService
dotnet run
```

## 🤝 Contribution

Les contributions sont les bienvenues!:

1. Fork le projet
2. Créer une branche (`git checkout -b feature/AmazingFeature`)
3. Commit tes changements (`git commit -m 'Add some AmazingFeature'`)
4. Push vers la branche (`git push origin feature/AmazingFeature`)
5. Ouvrir une Pull Request


## 📧 Contact

Pour toute question ou suggestion, n'hésite pas à ouvrir une issue!

---

**Fait avec ❤️ en .NET 10**