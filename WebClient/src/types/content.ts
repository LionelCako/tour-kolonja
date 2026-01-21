export interface ContentListDTO {
  content?: ContentMain[];
}

export interface ContentDTO {
  content?: ContentMain;
}

export interface ContentMain {
  id: number;
  hRef: string;
  heroImageUrl: string;
  heroHeader: string;
  heroText: string;
  heroTextColor?: string;
  backgroundColor?: string;
  quote?: string;
  quoteAuthor?: string;
  contentChildParent?: ContentChildParentDto[];
}

export interface ContentChildParentDto {
  parentHeader?: string;
  parentSubheader?: string;
  parentDescriptionText?: string;
  parentTemplate: string;
  parentBackground?: string;
  parentImage?: string;
  parentThemeColor?: string;
  parentBorder?: string;
  parentShadowBox?: string;
  parentSpecifier?: string;
  parentFontFamily?: string;
  parentOrder?: number;
  contentChild?: ContentChildDto[];
}

export interface ContentChildDto {
  childSpecifier?: string;
  childHeader?: string;
  childSubheader?: string;
  childText?: string;
  childImage?: string;
  childBackgroundColor?: string;
  childColor?: string;
  childOrder?: number;
}