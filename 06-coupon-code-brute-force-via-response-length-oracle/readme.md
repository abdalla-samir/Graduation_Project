# Lab 06 — Coupon Code Brute Force via Response-Length Oracle

Shoply storefront, White Box. Based on the Uber HackerOne #125505 report: the coupon endpoint answers with different-length messages per code state, has no attempt limit, and the internal discount code is short and predictable.

## Run

```
cd AwarexCouponlab
dotnet run --launch-profile http
```

- URL: http://localhost:5232
- Compiled CSS already included at `wwwroot/src/output.css`. Only run `npm install && npm run css` if you change Tailwind classes.
- Run `node sync-source.js` after editing backend files to refresh the white-box source viewer.

## Credentials

| Username | Password |
| --- | --- |
| `player` | `Player@1234` |
| `omar` | `Omar@1234` |

## Solving steps (Burp Suite)

1. Open http://localhost:5232 and sign in with `player` / `Player@1234`.
2. Go to **Products** (or **All** in the nav), pick any in-stock item (e.g. *Apple AirPods Pro 2*), click **Add to Cart**.
3. Open **Cart** in the header, click **Proceed to Checkout**.
4. Turn on Burp Proxy intercept. In the **Coupon Code** box type `SAVE10`, click **Apply**. Intercept the request:
   ```
   POST /api/apply-coupon
   Content-Type: application/json

   {"code":"SAVE10"}
   ```
5. Right-click the request, send it to **Intruder**.
6. **Positions** tab: clear every marker, highlight the value `SAVE10`, click **Add §**.
7. **Payloads** tab: set Payload type to **Numbers** with:
   - From: `0`
   - To: `9999`
   - Min integer digits: `4`
   - Prefix: `SHOPLY-`
8. Click **Start attack**, wait for the 10,000 requests (there is no rate limit), then click the **Length** column header:
   - `108` bytes → invalid code
   - `54` bytes → expired code (`SHOPLY-1177`)
   - `167` bytes, HTTP **200** → valid code: **`SHOPLY-4821`**
9. Back in checkout, enter `SHOPLY-4821` and click **Apply** — the order drops by 90%.
10. Click **Place Order**. The confirmation page reveals the flag:
    ```
    FLAG{COUPON_SECURITY_LAB_06}
    ```

The valid-response length varies slightly with the cart total; the invalid/expired lengths do not. If you add a different product, pick the row with HTTP status **200** (only one row is 200).

## Where the bug lives

- `services/couponservice.cs` — distinct messages for empty cart / invalid / expired / success, no attempt cap (`session.CouponAttempts` is incremented but never enforced).
- `labstorage/labdata.cs` — internal codes are `SHOPLY-` + 4 digits (`SHOPLY-4821` valid, `SHOPLY-1177` expired).
- `services/checkoutservice.cs` — order flag is returned when `DiscountPercentage >= 90`; internal coupons are accepted at checkout.

## Fix

- Return one uniform error response (same body, status and length) for every rejected code.
- Rate-limit `/api/apply-coupon` and add a CAPTCHA after repeated failures.
- Use long random internal codes and reject internal codes at checkout unless explicitly authorized.
