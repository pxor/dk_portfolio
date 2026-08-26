from django import forms
from .models import Collection, CollectionItem, AboutContent, ContactInfo


class CollectionForm(forms.ModelForm):
    class Meta:
        model = Collection
        fields = ['name', 'year', 'season', 'description', 'cover_image', 'is_published']
        widgets = {
            'name': forms.TextInput(attrs={'class': 'form-input', 'placeholder': 'e.g. Silhouettes of Tomorrow'}),
            'year': forms.NumberInput(attrs={'class': 'form-input'}),
            'season': forms.Select(attrs={'class': 'form-input form-select'}),
            'description': forms.Textarea(attrs={'class': 'form-input form-textarea', 'rows': 5}),
            'cover_image': forms.FileInput(attrs={'class': 'form-file-input', 'accept': 'image/*'}),
            'is_published': forms.CheckboxInput(),
        }


class CollectionItemForm(forms.ModelForm):
    class Meta:
        model = CollectionItem
        fields = ['image', 'title', 'description']
        widgets = {
            'image': forms.FileInput(attrs={'class': 'form-file-input', 'accept': 'image/*'}),
            'title': forms.TextInput(attrs={'class': 'form-input', 'placeholder': 'Title (optional)'}),
            'description': forms.TextInput(attrs={'class': 'form-input', 'placeholder': 'Caption (optional)'}),
        }


class AboutContentForm(forms.ModelForm):
    class Meta:
        model = AboutContent
        fields = ['bio', 'designer_statement', 'portrait_image']
        widgets = {
            'bio': forms.Textarea(attrs={'class': 'form-input form-textarea', 'rows': 8}),
            'designer_statement': forms.Textarea(attrs={'class': 'form-input form-textarea', 'rows': 3}),
            'portrait_image': forms.FileInput(attrs={'class': 'form-file-input', 'accept': 'image/*'}),
        }


class ContactInfoForm(forms.ModelForm):
    class Meta:
        model = ContactInfo
        fields = ['email', 'instagram', 'agency_name', 'agency_email', 'phone_number', 'contact_note']
        widgets = {
            'email': forms.EmailInput(attrs={'class': 'form-input'}),
            'instagram': forms.TextInput(attrs={'class': 'form-input', 'placeholder': 'handle (without @)'}),
            'agency_name': forms.TextInput(attrs={'class': 'form-input'}),
            'agency_email': forms.EmailInput(attrs={'class': 'form-input'}),
            'phone_number': forms.TextInput(attrs={'class': 'form-input'}),
            'contact_note': forms.Textarea(attrs={'class': 'form-input form-textarea', 'rows': 3}),
        }
