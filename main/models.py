from django.db import models
from django.utils import timezone


class Collection(models.Model):
    SEASON_CHOICES = [
        ('SS', 'Spring / Summer (SS)'),
        ('AW', 'Autumn / Winter (AW)'),
        ('RS', 'Resort (RS)'),
        ('PF', 'Pre-Fall (PF)'),
    ]

    name = models.CharField(max_length=120)
    year = models.IntegerField()
    season = models.CharField(max_length=2, choices=SEASON_CHOICES, default='SS')
    description = models.TextField(blank=True, default='')
    cover_image = models.ImageField(upload_to='uploads/', blank=True, null=True)
    cover_image_url = models.URLField(blank=True, default='')
    is_published = models.BooleanField(default=False)
    created_at = models.DateTimeField(default=timezone.now)

    class Meta:
        ordering = ['-year', 'season']

    def __str__(self):
        return f'{self.name} {self.season}{self.year}'

    @property
    def cover_src(self):
        if self.cover_image:
            return self.cover_image.url
        return self.cover_image_url or ''


class CollectionItem(models.Model):
    collection = models.ForeignKey(Collection, on_delete=models.CASCADE, related_name='items')
    image = models.ImageField(upload_to='uploads/', blank=True, null=True)
    image_url = models.URLField(blank=True, default='')
    title = models.CharField(max_length=200, blank=True, default='')
    description = models.TextField(blank=True, default='')
    order = models.IntegerField(default=0)

    class Meta:
        ordering = ['order']

    def __str__(self):
        return f'{self.collection.name} — {self.title or self.pk}'

    @property
    def image_src(self):
        if self.image:
            return self.image.url
        return self.image_url or ''


class AboutContent(models.Model):
    bio = models.TextField()
    designer_statement = models.TextField()
    portrait_image = models.ImageField(upload_to='uploads/', blank=True, null=True)
    portrait_image_url = models.URLField(blank=True, default='')
    updated_at = models.DateTimeField(auto_now=True)

    def __str__(self):
        return 'About Content'

    @property
    def portrait_src(self):
        if self.portrait_image:
            return self.portrait_image.url
        return self.portrait_image_url or ''


class ContactInfo(models.Model):
    email = models.EmailField()
    instagram = models.CharField(max_length=100, blank=True, default='')
    agency_name = models.CharField(max_length=200, blank=True, default='')
    agency_email = models.EmailField(blank=True, default='')
    phone_number = models.CharField(max_length=50, blank=True, default='')
    contact_note = models.TextField(blank=True, default='')
    updated_at = models.DateTimeField(auto_now=True)

    def __str__(self):
        return 'Contact Info'
