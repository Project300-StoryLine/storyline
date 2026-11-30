import { Component, computed, input } from '@angular/core';
import { DatePipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { Story } from '../../models/story';
import { storyImage, storyLatestDate, storySources } from '../../services/story';
import { ArticleImage } from '../article-image/article-image';

// A small card for one story, used in the "More developing stories" row on Home
@Component({
  selector: 'app-story-card',
  imports: [DatePipe, RouterLink, ArticleImage],
  templateUrl: './story-card.html',
})
export class StoryCard {
  story = input.required<Story>();

  image = computed(() => storyImage(this.story()));
  sources = computed(() => storySources(this.story()));
  latestDate = computed(() => storyLatestDate(this.story()));
}
