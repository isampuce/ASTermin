import { Component, EventEmitter, inject, OnDestroy, Output } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';

// The same rules as on the server
const ALLOWED_TYPES = ['image/jpeg', 'image/png', 'image/webp'];
const MAX_SIZE_MB = 2;
const MAX_IMAGES = 5;

interface SelectedImage {
  file: File;
  previewUrl: string;
}

/** Selects photos of the problem. The parent uploads them after booking. */
@Component({
  selector: 'app-image-picker',
  standalone: false,
  templateUrl: './image-picker.component.html',
  styleUrl: './image-picker.component.scss',
})
export class ImagePickerComponent implements OnDestroy {
  private translate = inject(TranslateService);

  @Output() filesChange = new EventEmitter<File[]>();

  readonly accept = ALLOWED_TYPES.join(',');
  readonly maxSizeMb = MAX_SIZE_MB;
  readonly maxImages = MAX_IMAGES;

  images: SelectedImage[] = [];
  errorMessage: string | null = null;

  ngOnDestroy(): void {
    this.images.forEach((x) => URL.revokeObjectURL(x.previewUrl));
  }

  onFilesSelected(input: HTMLInputElement): void {
    const files = Array.from(input.files ?? []);

    // Without this the same file could not be selected again
    input.value = '';
    this.errorMessage = null;

    for (const file of files) {
      this.errorMessage = this.validate(file);

      if (this.errorMessage) {
        break;
      }

      this.images.push({ file, previewUrl: URL.createObjectURL(file) });
    }

    this.emitFiles();
  }

  remove(image: SelectedImage): void {
    // The preview keeps the file in memory until it is released
    URL.revokeObjectURL(image.previewUrl);
    this.images = this.images.filter((x) => x !== image);
    this.errorMessage = null;
    this.emitFiles();
  }

  private validate(file: File): string | null {
    if (this.images.length >= MAX_IMAGES) {
      return this.translate.instant('RESERVATIONS.IMAGES_LIMIT', { max: MAX_IMAGES });
    }

    if (!ALLOWED_TYPES.includes(file.type)) {
      return this.translate.instant('VALIDATION.FILE_TYPE', { types: 'JPG, PNG, WEBP' });
    }

    if (file.size > MAX_SIZE_MB * 1024 * 1024) {
      return this.translate.instant('VALIDATION.FILE_SIZE', { max: MAX_SIZE_MB });
    }

    return null;
  }

  private emitFiles(): void {
    this.filesChange.emit(this.images.map((x) => x.file));
  }
}