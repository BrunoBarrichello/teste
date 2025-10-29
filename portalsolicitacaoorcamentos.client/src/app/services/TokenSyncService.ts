import { Injectable, effect } from "@angular/core";
import { TokenService } from "angular-tidsoftware";
import { BridgeStore, linkBridge } from "@webview-bridge/web";

type AppBridge = {
  setToken: (token: string) => Promise<void>,
};

@Injectable({ providedIn: 'root' })
export class TokenSyncService {

  bridge = linkBridge<BridgeStore<AppBridge>>();

  constructor(private tokenService: TokenService) {
    let primeiraExecucao = true;

    effect(() => {
      const token = this.tokenService.token();
      if (primeiraExecucao) {
        primeiraExecucao = false;
        return;
      }

      this.postTokenToWebView(token);
    });
  }

  async postTokenToWebView(token: string | null) {
    if (
      this.bridge.isWebViewBridgeAvailable &&
      this.bridge.isNativeMethodAvailable("setToken")
    ) {
      await this.bridge.setToken(token ?? "");
    }
  }
}
