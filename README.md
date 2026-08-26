# DK Atelier — Django Portfolio

Fashion designer portfolio site built with Django. Includes a public-facing site and a custom admin panel for managing collections, about content, and contact info.

## Requirements

- Python 3.11+
- pip

## Setup

**1. Create and activate a virtual environment**

```bash
python3 -m venv .venv
source .venv/bin/activate  # Windows: .venv\Scripts\activate
```

**2. Install dependencies**

```bash
pip install -r requirements.txt
```

**3. Run database migrations**

```bash
python manage.py migrate
```

**4. Seed the database** (creates admin user + sample collections)

```bash
python manage.py seed
```

**5. Start the development server**

```bash
python manage.py runserver
```

The site is now available at [http://localhost:8000](http://localhost:8000).

## Admin Panel

Go to [http://localhost:8000/admin/](http://localhost:8000/admin/)

Default credentials:
- **Username:** `admin`
- **Password:** `admin`

Change the credentials before deploying — edit `ADMIN_USERNAME` and `ADMIN_PASSWORD` in `portfolio/settings.py`, then run `python manage.py seed` again to apply.

## Project Structure

```
DK_port_django/
├── manage.py
├── requirements.txt
├── portfolio/              # Django project (settings, URLs)
│   ├── settings.py
│   └── urls.py
├── main/                   # Main app
│   ├── models.py           # Collection, CollectionItem, AboutContent, ContactInfo
│   ├── views.py            # Public + admin views
│   ├── forms.py            # Django ModelForms
│   ├── urls.py             # URL routing
│   └── management/
│       └── commands/
│           └── seed.py     # Database seeder
├── templates/
│   ├── base.html           # Public site layout
│   ├── home.html
│   ├── collections.html
│   ├── collection_detail.html
│   ├── about.html
│   ├── contact.html
│   └── admin_panel/        # Admin panel templates
│       ├── base.html
│       ├── login.html
│       ├── dashboard.html
│       ├── collections_*.html
│       ├── about_edit.html
│       └── contact_edit.html
├── static/
│   └── css/
│       └── app.css         # All styles
└── media/
    └── uploads/            # Uploaded images
```

## Pages

| URL | Description |
|-----|-------------|
| `/` | Home — latest 3 collections + designer statement |
| `/collections/` | Full collections grid |
| `/collections/<id>/` | Collection detail with lookbook gallery |
| `/about/` | Designer bio and portrait |
| `/contact/` | Contact details |
| `/admin/` | Admin dashboard |
| `/admin/collections/` | Manage collections |
| `/admin/about/` | Edit about content |
| `/admin/contact/` | Edit contact info |

## Image Uploads

Uploaded images are saved to `media/uploads/`. In development Django serves them automatically. For production, configure your web server (nginx/Apache) to serve the `media/` directory.

## Production Checklist

- Set `DEBUG = False` in `portfolio/settings.py`
- Set a strong `SECRET_KEY`
- Set `ALLOWED_HOSTS` to your domain
- Change `ADMIN_USERNAME` and `ADMIN_PASSWORD`
- Configure a proper web server to serve `static/` and `media/`
- Run `python manage.py collectstatic`
