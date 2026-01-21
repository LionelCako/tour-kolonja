import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { ContentService } from '../../../core/services/content-service';
import { ActivatedRoute } from '@angular/router';
import { AsyncPipe } from '@angular/common';
import { Observable, of, switchMap } from 'rxjs';
import { ContentDTO } from '../../../types/content';
import { AccountService } from '../../../core/services/account-service';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators, FormArray } from '@angular/forms';
import { TextInput } from "../../../shared/text-input/text-input";
import { ImageInput } from "../../../shared/image-input/image-input";
import { CommonModule } from '@angular/common';
import { DragScroll } from '../../../core/directives/drag-scroll';
import { Footer } from "../../../layout/footer/footer";

@Component({
  selector: 'app-content-details',
  imports: [AsyncPipe, ReactiveFormsModule, TextInput, ImageInput, CommonModule, DragScroll, Footer],
  templateUrl: './content-details.html',
  styleUrl: './content-details.css'
})
export class ContentDetails implements OnInit {
  private contentService = inject(ContentService);

  private route = inject(ActivatedRoute);
  private accountService = inject(AccountService);

  previewUrl = signal<string|null>(null);
  protected contentData: ContentDTO | null = null;

  protected isAdmin = computed(() => {
    return this.accountService.currentUser() !== null;
  });

  protected isEditMode = signal<boolean>(false);
  protected content$?: Observable<ContentDTO | null>

  protected contentForm: FormGroup;

  private objectUrlCache = new WeakMap<File, string>();

  private fb = inject(FormBuilder);

  constructor(){
      this.contentForm = this.fb.group({
        id: [0],
        hRef: ['', Validators.required],
        heroImageUrl: [],
        heroHeader: ['',Validators.required],
        heroContent: ['',Validators.required],
        heroTextColor: [''],
        backgroundColor: [''],
        quote: [''],
        quoteAuthor: [''],
        contentChildParent: this.fb.array([])
      });
  }

  get contentChildParent(): FormArray {
    return this.contentForm.get('contentChildParent') as FormArray;
  }

  createParent(): FormGroup {
    return this.fb.group({
      parentHeader: [''],
      parentSubheader: [''],
      parentDescriptionText: [''],
      parentTemplate: ['', Validators.required],
      parentImage: [''],
      parentBackground: [''],
      parentThemeColor: [''],
      parentBorder: [''],
      parentSpecifier: [''],
      parentShadowBox: [''],
      parentFontFamily: [''],
      parentOrder: [0],
      contentChild: this.fb.array([]) 
    });
  }

  createChild(): FormGroup {
    return this.fb.group({
      childSpecifier: [''],
      childHeader: [''],
      childSubheader: [''],
      childImage: [''],
      childText: [''],
      childBackgroundColor: [''],
      childColor: [''],
      childOrder: [0]
    });
  }
  addParent() {
    this.contentChildParent.push(this.createParent());
  }

  removeParent(index: number) {
    this.contentChildParent.removeAt(index);
  }
  addChild(parentIndex: number) {
    const parent = this.contentChildParent.at(parentIndex) as FormGroup;
    const children = parent.get('contentChild') as FormArray;
    children.push(this.createChild());
  }

  removeChild(parentIndex: number, childIndex: number) {
    const parent = this.contentChildParent.at(parentIndex) as FormGroup;
    const children = parent.get('contentChild') as FormArray;
    children.removeAt(childIndex);
  }

  ngOnInit() {
    this.content$ = this.route.paramMap.pipe(
      switchMap(params => {
        const id = params.get('id');
        if(id === '0' && this.isAdmin()){
          this.isEditMode.set(true);
          return of(null);
        }
        
        return id ? this.contentService.getContentById(id) : of(null);
      })
    );

    this.content$.subscribe(content => {
      this.contentData = content;

      if (content) {
        // reset form arrays before filling
        this.contentChildParent.clear();
        // patch top-level fields
        this.contentForm.patchValue({
          id: content.content?.id,
          hRef: content.content?.hRef ?? '',
          heroHeader: content.content?.heroHeader ?? '',
          heroContent: content.content?.heroText ?? '',
          heroTextColor: content.content?.heroTextColor ?? '',
          backgroundColor: content.content?.backgroundColor ?? '',
          quote: content.content?.quote ?? '',
          quoteAuthor: content.content?.quoteAuthor ?? ''
        });

        // rebuild parents/children
        (content.content?.contentChildParent ?? []).forEach(parent => {
          const parentGroup = this.createParent();

          parentGroup.patchValue({
            parentHeader: parent.parentHeader ?? '',
            parentSubheader: parent.parentSubheader ?? '',
            parentDescriptionText: parent.parentDescriptionText ?? '',
            parentTemplate: parent.parentTemplate ?? '',
            parentBackground: parent.parentBackground ?? '',
            parentThemeColor: parent.parentThemeColor ?? '',
            parentBorder: parent.parentBorder ?? '',
            parentSpecifier: parent.parentSpecifier ?? '',
            parentShadowBox: parent.parentShadowBox ?? '',
            parentFontFamily: parent.parentFontFamily ?? '',
            parentOrder: parent.parentOrder ?? 0
          });

          const childArray = parentGroup.get('contentChild') as FormArray;
          (parent.contentChild ?? []).forEach(child => {
            const childGroup = this.createChild();
            childGroup.patchValue({
              childSpecifier: child.childSpecifier ?? '',
              childHeader: child.childHeader ?? '',
              childSubheader: child.childSubheader ?? '',
              childText: child.childText ?? '',
              childBackgroundColor: child.childBackgroundColor ?? '',
              childColor: child.childColor ?? '',
              childOrder: child.childOrder ?? 0
            });
            childArray.push(childGroup);
          });

          this.contentChildParent.push(parentGroup);
        });
      }
    });
  }

  storeContent() {
    const raw = this.contentForm.getRawValue();
    const formData = new FormData();

    if (raw.heroImageUrl instanceof File) {
      formData.append("heroImageUrl", raw.heroImageUrl);
    }

    Object.entries(raw).forEach(([key, value]) => {
      if (key === "contentChildParent" || key === "heroImageUrl") return;
      if (value !== null && value !== undefined) {
        formData.append(key, value.toString());
      }
    });

    const parentsJson: any[] = [];

    raw.contentChildParent.forEach((parent: any, parentIndex: number) => {
      const parentCopy: any = { ...parent };

      if (parent.parentImage instanceof File) {
        formData.append(
          `ContentChildParent[${parentIndex}].ParentImage`,
          parent.parentImage
        );
      }
      
      parentCopy.parentImage = null;

      const childrenJson: any[] = [];
      parent.contentChild.forEach((child: any, childIndex: number) => {
        const childCopy: any = { ...child };

        if (child.childImage instanceof File) {
          formData.append(
            `ContentChildParent[${parentIndex}].ContentChild[${childIndex}].ChildImage`,
            child.childImage
          );
        }
        
        childCopy.childImage = null;

        childrenJson.push(childCopy);
      });

      parentCopy.contentChild = childrenJson;
      parentsJson.push(parentCopy);
    });
    
    formData.append(
      "json",
      JSON.stringify({
        ...raw,
        heroImageUrl: null,
        contentChildParent: parentsJson
      })
    );

    this.contentService.storeContent(formData).subscribe({
      next: (res) => console.log("Saved successfully", res),
      error: (err) => console.error("Save failed", err)
    });
  }

  getChildren(parentIndex: number): FormArray {
    const parent = this.contentChildParent.at(parentIndex) as FormGroup;
    return parent.get('contentChild') as FormArray;
  }

  onFileSelected(event: Event) {
    const input = event.target as HTMLInputElement;
    if (input.files && input.files[0]) {
      const file = input.files[0];

      const reader = new FileReader();
      reader.onload = () => {
        this.previewUrl.set(reader.result as string);
      };
      reader.readAsDataURL(file);
      this.contentForm.patchValue({ heroImageUrl: file });
    }
  }

  templateOptions = [
    { name: 'Carousel', preview: 'public/templates/carousel.JPG' },
    { name: 'Accordion', preview: 'public/templates/accordion.JPG' },
    { name: 'Card Container', preview: 'public/templates/card-container.JPG' },
    { name: 'Body Hero', preview: 'public/templates/body-hero.JPG' },
    { name: 'Skeleton', preview: 'public/templates/Skeleton.JPG' },
    { name: 'Text List', preview: 'public/templates/listing.JPG' }
  ];

  get orderedParents() {
    if (this.isEditMode()) {
      return [...(this.contentForm.value.contentChildParent ?? [])]
        .sort((a, b) => a.parentOrder - b.parentOrder);
    } else {
      return [...(this.contentData?.content?.contentChildParent ?? [])]
        .sort((a, b) => (a.parentOrder ?? 0) - (b.parentOrder ?? 0));
    }
  }

  getOrderedChildren(parent: any) {
    return [...(parent.contentChild ?? [])]
      .sort((a, b) => a.childOrder - b.childOrder);
  }

  getImageUrl(value: string | File | null): string | null {
    if (!value) return null;

    if (typeof value === 'string') {
      // already a URL (from DB)
      return value;
    }

    if (value instanceof File) {
      if (!this.objectUrlCache.has(value)) {
        this.objectUrlCache.set(value, URL.createObjectURL(value));
      }
      return this.objectUrlCache.get(value)!;
    }

    return null;
  }

  revokeObjectUrl(file: File) {
    const url = this.objectUrlCache.get(file);
    if (url) {
      URL.revokeObjectURL(url);
      this.objectUrlCache.delete(file);
    }
  }
}
