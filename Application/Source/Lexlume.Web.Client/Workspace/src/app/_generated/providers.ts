import { Injectable } from '@angular/core';
import { IEnumProvider } from './interfaces';

@Injectable({ providedIn: 'root' }) export class Providers
{
	getLanguages() : IEnumProvider[]
	{
		return [
		    { id: 1, name: 'German', description: 'German' },
		    { id: 2, name: 'English', description: 'English' }
		];
	}
	getPartOfSpeeches() : IEnumProvider[]
	{
		return [
		    { id: 1, name: 'Noun', description: 'Noun' },
		    { id: 2, name: 'Verb', description: 'Verb' },
		    { id: 3, name: 'Adjective', description: 'Adjective' },
		    { id: 4, name: 'Adverb', description: 'Adverb' },
		    { id: 5, name: 'Pronoun', description: 'Pronoun' },
		    { id: 6, name: 'Preposition', description: 'Preposition' },
		    { id: 7, name: 'Conjunction', description: 'Conjunction' },
		    { id: 8, name: 'Interjection', description: 'Interjection' },
		    { id: 9, name: 'Article', description: 'Article' },
		    { id: 10, name: 'Numeral', description: 'Numeral' },
		    { id: 11, name: 'Particle', description: 'Particle' },
		    { id: 12, name: 'Determiner', description: 'Determiner' }
		];
	}
	getWordTypes() : IEnumProvider[]
	{
		return [
		    { id: 1, name: 'BaseForm', description: 'Base Form' },
		    { id: 2, name: 'Singular', description: 'Singular' },
		    { id: 3, name: 'Plural', description: 'Plural' },
		    { id: 4, name: 'Infinitive', description: 'Infinitive' },
		    { id: 5, name: 'ConjugatedForm', description: 'Conjugated Form' },
		    { id: 6, name: 'PastParticiple', description: 'Past Participle' },
		    { id: 7, name: 'PresentParticiple', description: 'Present Participle' },
		    { id: 8, name: 'Comparative', description: 'Comparative' },
		    { id: 9, name: 'Superlative', description: 'Superlative' },
		    { id: 10, name: 'Positive', description: 'Positive' },
		    { id: 11, name: 'Imperative', description: 'Imperative' }
		];
	}
	getCEFRLevels() : IEnumProvider[]
	{
		return [
		    { id: 1, name: 'A1', description: 'A1 - Beginner' },
		    { id: 2, name: 'A2', description: 'A2 - Elementary' },
		    { id: 3, name: 'B1', description: 'B1 - Intermediate' },
		    { id: 4, name: 'B2', description: 'B2 - Upper Intermediate' },
		    { id: 5, name: 'C1', description: 'C1 - Advanced' },
		    { id: 6, name: 'C2', description: 'C2 - Proficiency' }
		];
	}
}
