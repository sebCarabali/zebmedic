import { Module } from '@nestjs/common';
import { AuthController } from './auth.controller.js';
import { CuentasApiClient } from './cuentas-api.client.js';
import { SessionStore } from './session-store.js';

@Module({
  controllers: [AuthController],
  providers: [CuentasApiClient, SessionStore],
  exports: [SessionStore],
})
export class AuthModule {}
