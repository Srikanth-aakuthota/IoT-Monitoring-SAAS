import { Injectable, NgZone } from '@angular/core';
import * as signalR from '@microsoft/signalr';
import { Subject } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class SignalRService {
  private hubConnection: signalR.HubConnection | null = null;
  private deviceStatusSubject = new Subject<any>();
  private alertSubject = new Subject<any>();

  deviceStatus$ = this.deviceStatusSubject.asObservable();
  alert$ = this.alertSubject.asObservable();

  constructor(private zone: NgZone) {}

  startConnection(token: string) {
    if (this.hubConnection) return;
    this.hubConnection = new signalR.HubConnectionBuilder()
      .withUrl('/hubs/devicestatus', {
        accessTokenFactory: () => token
      })
      .withAutomaticReconnect()
      .build();

    this.hubConnection.on('DeviceConnected', (data) => {
      this.zone.run(() => this.deviceStatusSubject.next({ type: 'connected', ...data }));
    });
    this.hubConnection.on('DeviceDisconnected', (data) => {
      this.zone.run(() => this.deviceStatusSubject.next({ type: 'disconnected', ...data }));
    });
    this.hubConnection.on('TelemetryReceived', (data) => {
      this.zone.run(() => this.deviceStatusSubject.next({ type: 'telemetry', ...data }));
    });
    this.hubConnection.on('AlertTriggered', (data) => {
      this.zone.run(() => this.alertSubject.next(data));
    });

    this.hubConnection.start().catch(err => console.error('SignalR error:', err));
  }

  stopConnection() {
    this.hubConnection?.stop();
    this.hubConnection = null;
  }
}
