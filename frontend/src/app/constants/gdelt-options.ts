// Hard-coded to match backend/StoryLineAPI/Services/GdeltQueryBuilder.cs and BigQuerySearchService.cs.

// GdeltQueryBuilder.TopicThemes keys
export const GDELT_TOPICS = [
  'Housing', 'Health', 'Crime', 'Politics', 'Economy', 'Education', 'Climate', 'Immigration',
];

// GdeltQueryBuilder.ApprovedSources, grouped into friendly names
// (BBC has two domains, so one pill sends both)
export const GDELT_SOURCES: { label: string; domains: string[] }[] = [
  { label: 'RTÉ', domains: ['rte.ie'] },
  { label: 'The Irish Times', domains: ['irishtimes.com'] },
  { label: 'Irish Examiner', domains: ['irishexaminer.com'] },
  { label: 'TheJournal.ie', domains: ['thejournal.ie'] },
  { label: 'The42', domains: ['the42.ie'] },
  { label: 'BreakingNews.ie', domains: ['breakingnews.ie'] },
  { label: 'IrishCentral', domains: ['irishcentral.com'] },
  { label: 'BBC', domains: ['bbc.co.uk', 'bbc.com'] },
  { label: 'The Guardian', domains: ['theguardian.com'] },
];

// ['RTÉ', 'BBC'] -> ['rte.ie', 'bbc.co.uk', 'bbc.com'], which is what the API expects
export function domainsFor(labels: string[]): string[] {
  return GDELT_SOURCES.filter(s => labels.includes(s.label)).flatMap(s => s.domains);
}

// GdeltQueryBuilder.MaxResults
export const GDELT_MAX_RESULTS = 100;

// appsettings.json BigQuery:MaxDays
export const GDELT_MAX_DAYS = 7;

// BigQuerySearchService.GdeltStartDate
export const GDELT_START_DATE = '2015-02-19';
