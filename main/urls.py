from django.urls import path
from . import views

urlpatterns = [
    # Public
    path('', views.home, name='home'),
    path('collections/', views.collections, name='collections'),
    path('collections/<int:pk>/', views.collection_detail, name='collection_detail'),
    path('about/', views.about, name='about'),
    path('contact/', views.contact, name='contact'),

    # Admin panel
    path('admin/login/', views.admin_login, name='admin_login'),
    path('admin/logout/', views.admin_logout, name='admin_logout'),
    path('admin/', views.admin_dashboard, name='admin_dashboard'),
    path('admin/collections/', views.admin_collections_index, name='admin_collections_index'),
    path('admin/collections/create/', views.admin_collections_create, name='admin_collections_create'),
    path('admin/collections/<int:pk>/edit/', views.admin_collections_edit, name='admin_collections_edit'),
    path('admin/collections/<int:pk>/delete/', views.admin_collections_delete, name='admin_collections_delete'),
    path('admin/collections/<int:pk>/items/add/', views.admin_item_add, name='admin_item_add'),
    path('admin/collections/<int:pk>/items/<int:item_pk>/delete/', views.admin_item_delete, name='admin_item_delete'),
    path('admin/about/', views.admin_about_edit, name='admin_about_edit'),
    path('admin/contact/', views.admin_contact_edit, name='admin_contact_edit'),
]
