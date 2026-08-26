from django.shortcuts import render, get_object_or_404, redirect
from django.contrib.auth import authenticate, login, logout
from django.contrib.auth.decorators import login_required
from django.views.decorators.http import require_POST
from django.utils import timezone

from .models import Collection, CollectionItem, AboutContent, ContactInfo
from .forms import CollectionForm, CollectionItemForm, AboutContentForm, ContactInfoForm


# ── Public views ─────────────────────────────────────────────────────────────

def home(request):
    collections = (
        Collection.objects
        .filter(is_published=True)
        .prefetch_related('items')[:3]
    )
    about = AboutContent.objects.first()
    return render(request, 'home.html', {
        'collections': collections,
        'about': about,
    })


def collections(request):
    all_collections = Collection.objects.filter(is_published=True)
    return render(request, 'collections.html', {'collections': all_collections})


def collection_detail(request, pk):
    collection = get_object_or_404(Collection, pk=pk, is_published=True)
    return render(request, 'collection_detail.html', {'collection': collection})


def about(request):
    about_content = AboutContent.objects.first()
    return render(request, 'about.html', {'about': about_content})


def contact(request):
    contact_info = ContactInfo.objects.first()
    return render(request, 'contact.html', {'contact': contact_info})


# ── Admin views ───────────────────────────────────────────────────────────────

def admin_login(request):
    if request.user.is_authenticated:
        return redirect('admin_dashboard')
    error = None
    if request.method == 'POST':
        username = request.POST.get('username', '')
        password = request.POST.get('password', '')
        user = authenticate(request, username=username, password=password)
        if user is not None and user.is_staff:
            login(request, user)
            return redirect(request.GET.get('next', 'admin_dashboard'))
        error = 'Invalid username or password.'
    return render(request, 'admin_panel/login.html', {'error': error})


def admin_logout(request):
    logout(request)
    return redirect('admin_login')


@login_required
def admin_dashboard(request):
    total = Collection.objects.count()
    published = Collection.objects.filter(is_published=True).count()
    drafts = total - published
    return render(request, 'admin_panel/dashboard.html', {
        'total': total,
        'published': published,
        'drafts': drafts,
    })


@login_required
def admin_collections_index(request):
    all_collections = Collection.objects.all()
    return render(request, 'admin_panel/collections_index.html', {
        'collections': all_collections,
    })


@login_required
def admin_collections_create(request):
    form = CollectionForm(request.POST or None, request.FILES or None,
                          initial={'year': timezone.now().year, 'season': 'SS'})
    if form.is_valid():
        form.save()
        return redirect('admin_collections_index')
    return render(request, 'admin_panel/collections_create.html', {'form': form})


@login_required
def admin_collections_edit(request, pk):
    collection = get_object_or_404(Collection, pk=pk)
    form = CollectionForm(request.POST or None, request.FILES or None, instance=collection)
    item_form = CollectionItemForm()
    if form.is_valid():
        form.save()
        return redirect('admin_collections_index')
    return render(request, 'admin_panel/collections_edit.html', {
        'collection': collection,
        'form': form,
        'item_form': item_form,
    })


@login_required
@require_POST
def admin_collections_delete(request, pk):
    collection = get_object_or_404(Collection, pk=pk)
    collection.delete()
    return redirect('admin_collections_index')


@login_required
@require_POST
def admin_item_add(request, pk):
    collection = get_object_or_404(Collection, pk=pk)
    image = request.FILES.get('image')
    if image:
        max_order = collection.items.order_by('-order').values_list('order', flat=True).first()
        item = CollectionItem(
            collection=collection,
            image=image,
            title=request.POST.get('title', ''),
            description=request.POST.get('description', ''),
            order=(max_order + 1) if max_order is not None else 0,
        )
        item.save()
    return redirect('admin_collections_edit', pk=pk)


@login_required
@require_POST
def admin_item_delete(request, pk, item_pk):
    item = get_object_or_404(CollectionItem, pk=item_pk, collection_id=pk)
    item.delete()
    return redirect('admin_collections_edit', pk=pk)


@login_required
def admin_about_edit(request):
    about_content = AboutContent.objects.first()
    if about_content is None:
        about_content = AboutContent(bio='', designer_statement='')
    form = AboutContentForm(request.POST or None, request.FILES or None, instance=about_content)
    saved = False
    if form.is_valid():
        form.save()
        saved = True
    return render(request, 'admin_panel/about_edit.html', {'form': form, 'saved': saved})


@login_required
def admin_contact_edit(request):
    contact_info = ContactInfo.objects.first()
    if contact_info is None:
        contact_info = ContactInfo(email='')
    form = ContactInfoForm(request.POST or None, instance=contact_info)
    saved = False
    if form.is_valid():
        form.save()
        saved = True
    return render(request, 'admin_panel/contact_edit.html', {'form': form, 'saved': saved})
