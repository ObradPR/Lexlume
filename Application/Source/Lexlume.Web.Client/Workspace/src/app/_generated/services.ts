import { Injectable } from '@angular/core';
import { HttpParams, HttpClient } from '@angular/common/http';
import { SettingsService } from '../services/settings.service';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';
import { IBaseResponseWrapper } from './interfaces';
import { IRegistrationDto } from './interfaces';
import { ILoginDto } from './interfaces';
import { IResponseWrapper } from './interfaces';
import { IAuthenticatedUserDto } from './interfaces';

@Injectable({ providedIn: 'root' }) export abstract class BaseController
{
	constructor (protected httpClient: HttpClient, protected settingsService: SettingsService) { } 
}
@Injectable({ providedIn: 'root' }) export class AuthController extends BaseController
{
	public Registration(data: IRegistrationDto) : Observable<IBaseResponseWrapper | null>
	{
		const body = <any>data;
		return this.httpClient.post<IBaseResponseWrapper>(
		this.settingsService.createApiUrl('Auth/Registration'),
		body,
		{
			responseType: 'json',
			observe: 'response',
			withCredentials: true
		})
		.pipe(map(response => response.body));
		
	}
	public LogIn(data: ILoginDto) : Observable<IBaseResponseWrapper | null>
	{
		const body = <any>data;
		return this.httpClient.post<IBaseResponseWrapper>(
		this.settingsService.createApiUrl('Auth/LogIn'),
		body,
		{
			responseType: 'json',
			observe: 'response',
			withCredentials: true
		})
		.pipe(map(response => response.body));
		
	}
	public LogOut() : Observable<IBaseResponseWrapper | null>
	{
		return this.httpClient.post<IBaseResponseWrapper>(
		this.settingsService.createApiUrl('Auth/LogOut'),
		null,
		{
			responseType: 'json',
			observe: 'response',
			withCredentials: true
		})
		.pipe(map(response => response.body));
		
	}
	constructor (httpClient: HttpClient, settingsService: SettingsService)
	{
		super(httpClient, settingsService);
	}
}
@Injectable({ providedIn: 'root' }) export class UserController extends BaseController
{
	public GetCurrent() : Observable<IResponseWrapper<IAuthenticatedUserDto> | null>
	{
		return this.httpClient.get<IResponseWrapper<IAuthenticatedUserDto>>(
		this.settingsService.createApiUrl('User/GetCurrent'),
		{
			responseType: 'json',
			observe: 'response',
			withCredentials: true
		})
		.pipe(map(response => response.body));
		
	}
	constructor (httpClient: HttpClient, settingsService: SettingsService)
	{
		super(httpClient, settingsService);
	}
}
