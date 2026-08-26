from django.core.management.base import BaseCommand
from django.contrib.auth import get_user_model
from django.conf import settings

from main.models import Collection, CollectionItem, AboutContent, ContactInfo

User = get_user_model()


class Command(BaseCommand):
    help = 'Seed the database with initial data and create the admin user'

    def handle(self, *args, **options):
        self._create_admin()
        self._seed_about()
        self._seed_contact()
        self._seed_collections()
        self.stdout.write(self.style.SUCCESS('Database seeded successfully.'))

    def _create_admin(self):
        username = getattr(settings, 'ADMIN_USERNAME', 'admin')
        password = getattr(settings, 'ADMIN_PASSWORD', 'changeme-before-deploy')
        user, created = User.objects.get_or_create(username=username)
        user.set_password(password)
        user.is_staff = True
        user.is_superuser = True
        user.save()
        if created:
            self.stdout.write(f'  Created admin user: {username}')
        else:
            self.stdout.write(f'  Updated admin user: {username}')

    def _seed_about(self):
        if AboutContent.objects.exists():
            return
        AboutContent.objects.create(
            bio=(
                'Born in the interstitial space between architecture and the body, '
                "DK's work is a sustained meditation on absence.\n\n"
                'Trained in structural engineering before turning to fashion, the designer '
                'approaches fabric the way a sculptor approaches void — as something to be '
                'carved away rather than added. Each collection begins with a single material '
                'constraint: one fabric, one colour, one silhouette. What remains after '
                'reduction is the collection.\n\n'
                'Based between Berlin and Antwerp, DK has shown at Paris Fashion Week since '
                '2019. The atelier accepts no commissions. Each piece is made once.'
            ),
            designer_statement=(
                'The garment is not clothing. It is the space between the body and the world '
                '— and that space should be as precise as a surgical cut.'
            ),
        )
        self.stdout.write('  Seeded about content')

    def _seed_contact(self):
        if ContactInfo.objects.exists():
            return
        ContactInfo.objects.create(
            email='studio@dk-atelier.com',
            instagram='dk.atelier',
            agency_name='ARCHIVE Representation',
            agency_email='press@archiverepresentation.com',
            contact_note=(
                'For press, editorial and institutional inquiries only. '
                'The atelier does not respond to styling or personal shopping requests.'
            ),
        )
        self.stdout.write('  Seeded contact info')

    def _seed_collections(self):
        if Collection.objects.exists():
            return

        c1 = Collection.objects.create(
            name='Memento Mori',
            year=2025,
            season='AW',
            description=(
                'A study in compression. Eight looks constructed entirely from a single bolt '
                'of heavyweight Japanese wool crepe. The silhouettes reference medieval '
                'mourning dress — swollen shoulders, collapsed torsos, hems that drag — '
                'reinterpreted through the lens of Brutalist architecture. Black is not a '
                'colour here. It is an absence of choice.'
            ),
            cover_image_url='https://images.unsplash.com/photo-1509631179647-0177331693ae?w=900&q=80',
            is_published=True,
        )
        for i, (url, title) in enumerate([
            ('https://images.unsplash.com/photo-1509631179647-0177331693ae?w=900&q=80', 'Look 01'),
            ('https://images.unsplash.com/photo-1558618666-fcd25c85cd64?w=900&q=80', 'Look 02'),
            ('https://images.unsplash.com/photo-1515886657613-9f3515b0c78f?w=900&q=80', 'Look 03'),
            ('https://images.unsplash.com/photo-1469334031218-e382a71b716b?w=900&q=80', 'Look 04'),
        ]):
            CollectionItem.objects.create(collection=c1, image_url=url, title=title, order=i)

        c2 = Collection.objects.create(
            name='White Noise',
            year=2025,
            season='SS',
            description=(
                'The inverse of the previous collection. Twelve looks in raw unbleached '
                'cotton and washed silk — all white, or what passes for white when fabric '
                'has been allowed to exist in time. Seams are exposed, hems are raw, lining '
                'is exterior. The collection asks what a garment looks like when there is '
                'nothing left to hide.'
            ),
            cover_image_url='https://images.unsplash.com/photo-1751973016433-377b96694b0a?w=900&q=80',
            is_published=True,
        )
        for i, (url, title) in enumerate([
            ('https://images.unsplash.com/photo-1751973016433-377b96694b0a?w=900&q=80', 'Look 01'),
            ('https://images.unsplash.com/photo-1485968579580-b6d095142e6e?w=900&q=80', 'Look 02'),
            ('https://images.unsplash.com/photo-1496747611176-843222e1e57c?w=900&q=80', 'Look 03'),
        ]):
            CollectionItem.objects.create(collection=c2, image_url=url, title=title, order=i)

        c3 = Collection.objects.create(
            name='Concrete Garden',
            year=2024,
            season='AW',
            description=(
                'Shot in an abandoned water treatment plant outside Plovdiv. The collection '
                'explores the tension between organic form and industrial material — leather '
                'as bark, PVC as petals, galvanized steel boning in place of crinoline. '
                'Nature reclaiming architecture, or architecture reclaiming nature. It was '
                'unclear during production which was winning.'
            ),
            cover_image_url='https://images.unsplash.com/photo-1627546838454-c0deca0d41cd?w=900&q=80',
            is_published=True,
        )
        for i, (url, title) in enumerate([
            ('https://images.unsplash.com/photo-1627546838454-c0deca0d41cd?w=900&q=80', 'Look 01'),
            ('https://images.unsplash.com/photo-1554412933-514a83d2f3c8?w=900&q=80', 'Look 02'),
        ]):
            CollectionItem.objects.create(collection=c3, image_url=url, title=title, order=i)

        Collection.objects.create(
            name='Threshold',
            year=2024,
            season='SS',
            description='Work in progress.',
            is_published=False,
        )

        self.stdout.write('  Seeded 4 collections')
