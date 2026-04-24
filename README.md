# ParkManager — Système de Gestion de Stationnement

Application web ASP.NET Core 9 permettant de gérer les entrées/sorties de véhicules dans un stationnement, avec calcul automatique de tarifs et tableau de bord en temps réel.

---

## Table des matières

- [Technologies utilisées](#technologies-utilisées)
- [Prérequis](#prérequis)
- [Configuration de la base de données](#configuration-de-la-base-de-données)
- [Configuration du projet](#configuration-du-projet)
- [Lancer le projet](#lancer-le-projet)
- [Structure du projet](#structure-du-projet)
- [API REST — Endpoints](#api-rest--endpoints)
- [Tarification](#tarification)
- [Migrations EF Core](#migrations-ef-core)

---

## Technologies utilisées

| Composant | Version |
|---|---|
| .NET | 9.0 |
| ASP.NET Core | 9.0 |
| Entity Framework Core | 9.0.0 |
| MySQL Provider | Pomelo 9.0.0 |
| Swagger (OpenAPI) | Swashbuckle 10.1.7 |
| Frontend | HTML + Bootstrap 5.3 + Vanilla JS |

---

## Prérequis

Avant de commencer, assurez-vous d'avoir installé :

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9)
- [MySQL Server 8.0+](https://dev.mysql.com/downloads/mysql/)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) ou VS Code avec extension C#

### Vérifier l'installation

```bash
dotnet --version   # Doit afficher 9.x.x ou supérieur
mysql --version
```

---

## Configuration de la base de données

### Étape 1 — Créer la base de données MySQL

```sql
mysql -u root -p

CREATE DATABASE gestion_stationnement
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

SHOW DATABASES;
EXIT;
```

### Étape 2 — Configurer la connexion

Modifiez `appsettings.json` à la racine du projet :

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=gestion_stationnement;Uid=root;Pwd=VOTRE_MOT_DE_PASSE;"
  },
  "Pricing": {
    "Tarif15Min": 2.50,
    "TarifHeure": 8.00,
    "TarifJour": 35.00
  }
}
```

> ⚠️ Remplacez `VOTRE_MOT_DE_PASSE` par votre mot de passe MySQL.  
> Si MySQL n'a pas de mot de passe, utilisez `Pwd=;`.

### Étape 3 — Appliquer les migrations EF Core

```bash
cd "Gestion_Stationnement"
dotnet ef database update
```

Cette commande crée automatiquement les 3 tables :
- `vehicules`
- `session_stationnement`
- `audit_modification`

---

## Configuration du projet

### Tarification (modifiable sans recompiler)

```json
"Pricing": {
  "Tarif15Min": 2.50,
  "TarifHeure": 8.00,
  "TarifJour": 35.00
}
```

---

## Lancer le projet

### Option A — Visual Studio 2022

1. Ouvrir `GestionStationnement.slnx`
2. Appuyer sur **F5** ou **Ctrl+F5**

### Option B — Ligne de commande

```bash
cd "Gestion_Stationnement"
dotnet restore
dotnet build
dotnet run
```

### URLs disponibles

| URL | Description |
|-----|-------------|
| `https://localhost:53999/` | Interface utilisateur |
| `https://localhost:53999/swagger` | Documentation API |
| `http://localhost:54000/` | Accès HTTP |

> 💡 Si le navigateur bloque le certificat HTTPS : `dotnet dev-certs https --trust`

---

## Structure du projet

```
GestionStationnement/
├── Controllers/
│   ├── SessionsController.cs      # API sessions de stationnement
│   └── VehiculesController.cs     # API véhicules
├── Data/
│   └── ApplicationDbContext.cs    # Contexte Entity Framework Core
├── DTOs/                          # Objets de transfert de données
├── Migrations/                    # Migrations EF Core (auto-générées)
├── Models/
│   ├── Vehicule.cs
│   ├── SessionStationnement.cs
│   └── AuditModification.cs
├── Repositories/                  # Pattern Repository (accès données)
│   ├── IVehiculeRepository.cs / VehiculeRepository.cs
│   ├── ISessionRepository.cs  / SessionRepository.cs
│   └── IAuditRepository.cs    / AuditRepository.cs
├── Services/
│   ├── IPricingService.cs         # Interface calcul tarifs
│   └── PricingService.cs          # Logique de tarification
├── wwwroot/
│   ├── index.html                 # Page principale (frontend)
│   ├── app.js                     # JavaScript (API calls, navigation)
│   └── styles.css                 # Styles personnalisés
├── appsettings.json               # Configuration (DB, tarifs)
├── Program.cs                     # Point d'entrée et DI
└── GestionStationnement.csproj
```

---

## API REST — Endpoints

### Véhicules — `/api/vehicules`

| Méthode | Route | Description |
|---------|-------|-------------|
| `GET` | `/api/vehicules` | Lister tous les véhicules |
| `GET` | `/api/vehicules/{id}` | Obtenir un véhicule |
| `POST` | `/api/vehicules` | Créer un véhicule |
| `PUT` | `/api/vehicules/{id}` | Modifier un véhicule |
| `DELETE` | `/api/vehicules/{id}` | Supprimer un véhicule |

**Body POST/PUT :**
```json
{
  "marque": "Toyota",
  "modele": "Corolla",
  "couleur": "Blanc",
  "description": "Optionnel"
}
```

### Sessions — `/api/sessions`

| Méthode | Route | Description |
|---------|-------|-------------|
| `POST` | `/api/sessions/entree` | Enregistrer une entrée |
| `PUT` | `/api/sessions/{id}/sortie` | Enregistrer une sortie (calcule montant) |
| `PUT` | `/api/sessions/{id}/modifier` | Modifier une session terminée |
| `GET` | `/api/sessions/actives` | Sessions en cours |
| `GET` | `/api/sessions/stats` | Statistiques tableau de bord |
| `GET` | `/api/sessions/periode?dateDebut=&dateFin=` | Historique par période |
| `GET` | `/api/sessions/{id}` | Détail d'une session |
| `GET` | `/api/sessions/{id}/audit` | Historique modifications |

**Body POST entrée :**
```json
{ "vehiculeId": 1 }
```

---

## Tarification

| Durée | Règle |
|-------|-------|
| 0 – 15 min | 2,50 $ fixe |
| 15 min – 1h | Tranches de 15 min × 2,50 $ |
| 1h – 24h | 8,00 $ / heure |
| 24h et + | 35,00 $ / jour (plafonné) |

---

## Migrations EF Core

```bash
# Créer une nouvelle migration
dotnet ef migrations add NomDeLaMigration

# Appliquer les migrations
dotnet ef database update

# Voir l'état des migrations
dotnet ef migrations list

# Supprimer la dernière migration
dotnet ef migrations remove

# Revenir à une migration précédente
dotnet ef database update NomMigrationPrecedente

# ⚠️ Réinitialiser complètement (SUPPRIME TOUTES LES DONNÉES)
dotnet ef database drop --force
dotnet ef migrations add InitialCreate
dotnet ef database update
```

---

## Résolution des problèmes

### ❌ Connexion MySQL impossible
```
Unable to connect to any of the specified MySQL hosts
```
- Vérifier que MySQL est démarré
- Vérifier la chaîne de connexion dans `appsettings.json`
- Vérifier le port (défaut : 3306)

### ❌ Certificat HTTPS non approuvé
```bash
dotnet dev-certs https --trust
```

### ❌ Port déjà utilisé
Modifier le port dans `Properties/launchSettings.json`.

---

## Licence

Projet académique — Cégep de Trois-Rivières © 2024
