# Payment setup

## Customer payments

- Customers can choose cash, or pay online through Stripe Checkout after the artisan completes the job.
- Checkout is hosted by Stripe; the application does not collect card numbers or security codes.
- An online payment remains pending until a signed Stripe webhook confirms it. Returning to the success URL alone never marks a payment as paid.
- Stripe Checkout shows the payment methods enabled and eligible for the connected Stripe account. Confirm the account's country, currencies, and payment methods in Stripe before launch.
- Cash remains pending until an administrator records receipt in the admin payments page.

## Artisan withdrawals

Artisans can request withdrawals by InstaPay, Fawry, or Vodafone Cash. These are payout destinations only; they are not customer checkout gateways. An administrator sends each transfer and marks it paid. No automatic payout-provider API is connected.

## Configure Stripe Checkout

Use Stripe test mode during development. From the `AidAmena.PL` directory, set secrets without putting them in source control or chat:

```powershell
dotnet user-secrets set "Payments:Stripe:SecretKey" "sk_test_..."
dotnet user-secrets set "Payments:Stripe:WebhookSecret" "whsec_..."
```

`PublishableKey` (`pk_test_...`) is safe for browser use but is not required by this server-created, Stripe-hosted Checkout flow. The server Secret Key and the webhook signing secret are required. Keep them in User Secrets locally and the deployment secret store in production.

The customer is redirected directly to Stripe's hosted card checkout. The email comes from the customer's Aid Amena account; no fake card details are inserted. Set the business display name, logo, and checkout colors in Stripe Dashboard under branding/payment-page settings. Apple Pay, Link, and saved-card suggestions depend on the Stripe account and the customer's browser/device; Stripe decides whether they are eligible to show.

For local Visual Studio testing, Development already uses `https://localhost:7044` and run Stripe CLI to forward events:

```powershell
stripe listen --forward-to https://localhost:7044/api/payments/stripe/webhook
```

Copy the `whsec_...` value printed by Stripe CLI into `Payments:Stripe:WebhookSecret`. Keep the CLI running while testing. In production, use the dashboard endpoint and its separate signing secret instead.

In Stripe's test dashboard, create a webhook endpoint for:

```text
https://your-public-https-domain/api/payments/stripe/webhook
```

Subscribe to `checkout.session.completed`, `checkout.session.async_payment_succeeded`, `checkout.session.async_payment_failed`, and `checkout.session.expired`. Copy that endpoint's signing secret (`whsec_...`) into User Secrets. A public HTTPS URL is required for Stripe to deliver webhooks; `localhost` alone cannot receive them.

Apply the database migrations before deploying. The current payment reference columns store the Stripe Checkout Session ID and PaymentIntent ID.

## Production checklist

Use live-mode `sk_live_...` and a live webhook signing secret from the live endpoint, set the real HTTPS domain, and verify the Stripe account can accept payments for the business's country and desired payment methods. Stripe currently lists supported business countries on its [global availability page](https://stripe.com/global); Egypt is not listed, so an Egyptian business cannot onboard directly unless Stripe changes availability or the business has a legitimate entity/account in a supported country. EGP is a supported presentment currency in some account regions, but the account's country and enabled methods determine actual eligibility.
