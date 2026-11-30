import { eLanguage } from './enums';
import { ePartOfSpeech } from './enums';
import { eWordType } from './enums';
import { eCEFRLevel } from './enums';
import { eSystemRole } from './enums';

export interface IBaseDto
{
	id: number;
}
export interface IGermanVocabularyDto extends IVocabularyDto
{
	article: string;
}
export interface IVocabularyDto extends IBaseDto
{
	languageId: eLanguage;
	word: string;
	partOfSpeechId: ePartOfSpeech;
	wordTypeId: eWordType;
	parentVocabularyId?: number;
	example: string;
	levelId: eCEFRLevel;
}
export interface IEnumProvider
{
	id: number;
	name: string;
	description: string;
}
export interface ILoginDto
{
	username: string;
	password: string;
}
export interface IRegistrationDto
{
	fullName: string;
	username: string;
	email: string;
	password: string;
	confirmPassword: string;
	dateOfBirth?: Date | null;
}
export interface IAuthenticatedUserDto
{
	id: number;
	username: string;
	email: string;
	roleId: eSystemRole;
}
export interface IPagingResult<TEntity>
{
	data: TEntity[];
	total: number;
}
export interface ISearchOptions
{
	skip: number;
	take: number;
	sortingOptions: ISortingOptions[];
	filter: string;
	totalCount?: boolean;
}
export interface ISortingOptions
{
	field: string;
	dir: string;
	desc: boolean;
}
export interface IVocabularySearchOptions extends ISearchOptions
{
	id?: number;
	partOfSpeechId?: ePartOfSpeech;
	wordTypeId?: eWordType;
	levelId?: eCEFRLevel;
}
export interface IBaseResponseWrapper
{
	isSuccess: boolean;
	errors: IError[];
	code: number;
}
export interface IError
{
	key: string;
	value: string;
}
export interface IResponseWrapper<T> extends IBaseResponseWrapper
{
	data: T;
}
