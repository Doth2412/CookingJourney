# CookingJourney: Tài liệu thiết kế game

**Bản:** 0.3, 2026-12-27
**Trạng thái:** cả bốn chặng và kết thúc chơi được bằng khối hộp. Chỗ nào bản chơi được khác tài liệu thì xem mục 17. Mọi con số là điểm xuất phát, sẽ chỉnh sau khi chơi thử.

Mục đánh dấu **[Đề xuất]** là điều tôi tự chọn, bạn chưa duyệt. Danh sách đầy đủ ở mục 16.

---

## 1. Tóm tắt

Bạn thừa kế một quầy burger, một khoản nợ vô lý và một công thức sốt bị xé mất. Bạn nấu bằng tay, kiếm tiền, nâng cấp, trả nợ. Mỗi lần trả xong một chủ nợ, bạn lấy lại một mảnh công thức và quán điên thêm một bậc: từ lật từng miếng thịt tới nướng burger bằng núi lửa cho người ngoài hành tinh.

| | |
|---|---|
| **Thể loại** | Nấu ăn góc nhìn thứ nhất + incremental, có quản lý nhẹ |
| **Nền tảng** | PC, chuột và bàn phím, chơi đơn |
| **Độ dài** | Khoảng 5 giờ tới kết thúc, sau đó có chế độ vô tận **[Đề xuất]** |
| **Một ngày game** | Khoảng 6 phút |
| **Giọng** | Hài tỉnh bơ. Thế giới ngày càng vô lý, còn mọi người cư xử như bình thường |

### Bốn nguyên tắc
Khi phân vân một tính năng, dùng bốn câu này để quyết định.

1. **Tay phải đã.** Mỗi thao tác nấu có tiếng, hình và phản hồi rõ. Thao tác nào làm 50 lần thấy chán thì sửa hoặc bỏ.
2. **Nâng cấp đổi cách chơi.** Mỗi chặng thêm một động tác mới, không chỉ thêm số 0.
3. **Máy lo số lượng, bạn lo chất lượng.** Tự động hóa không bao giờ làm bạn thừa.
4. **Quản lý ngắn mà nặng.** Tối đa 2 phút và 4 quyết định mỗi ngày.

---

## 2. Vòng chơi

### Trong một ngày

```
QUẢN LÝ (quán đóng cửa, khoảng 1–2 phút, không đếm giờ)
  Kết sổ → Trả nợ / nâng cấp → Chọn menu, giá → Đặt nguyên liệu
        ↓  lật bảng "MỞ CỬA"
COOK & PREP (khoảng 4–5 phút)
  Sơ chế (không đếm giờ) → bấm chuông → Phục vụ (4 phút) → Khách cuối ra về
        ↓  lật bảng "ĐÓNG CỬA"
```

- Hai giai đoạn tách hẳn nhau. Lúc phục vụ không mua nâng cấp, lúc quản lý không có khách.
- Quán luôn mở đủ 4 phút. Không ai biết trước hôm nay có bao nhiêu khách. Hết giờ thì ngừng nhận khách mới, khách đang ở trong quán vẫn được phục vụ.
- Game tự lưu mỗi khi đóng cửa. Thoát giữa ca thì chơi lại từ đầu ca đó.

### Cả game

Nấu → tiền → nâng cấp → nấu được nhiều và đắt hơn → trả nợ → mảnh công thức → cú nhảy lớn, động tác mới → lặp lại ở chặng sau.

---

## 3. Điều khiển

| Phím | Việc |
|---|---|
| **WASD** / chuột | Đi / nhìn |
| **Chuột trái** | Cầm, đặt, dùng thứ đang nhìn vào |
| **Chuột phải** | Hành động đặc biệt của thứ đang cầm: ném, bắn, phun |
| **Tab** (giữ) | Xem các order đang chờ |
| **R** | Xoay đồ khi kê bếp (chỉ ở giai đoạn quản lý) |
| **Esc** | Tạm dừng |

- Tay cầm được **1 món** hoặc **1 khay**. Đồ cầm hiện ở góc dưới phải.
- Thứ đang nhìn có viền sáng và một dòng chữ ngắn, ví dụ "Lật thịt".
- Vùng nhận chuột rộng hơn hình, để không phải ngắm chính xác khi đang vội.
- Không nhảy, không ngồi, không chạy nhanh. Tốc độ đi là một thứ để nâng cấp.

---

## 4. Nấu ăn

### 4.1 Nướng thịt
Mỗi miếng thịt có hai mặt. Mỗi mặt chín riêng và chỉ mặt đang úp xuống mới chín.

| Thời gian của mặt đó | Trạng thái | Nhìn và nghe |
|---|---|---|
| 0–5 giây | Sống | Đỏ, xèo nhỏ |
| 5–7 giây | Được | Nâu nhạt, xèo vừa |
| **7–10 giây** | **Hoàn hảo** | Nâu vàng, xèo giòn, có tiếng "ting" nhỏ lúc bắt đầu |
| 10–14 giây | Quá lửa | Nâu sậm, khói xám |
| Trên 14 giây | Cháy | Đen, khói đen |

- Chất lượng miếng thịt lấy theo **mặt tệ hơn**.
- Bấm vào thịt trên chảo để lật. Bấm lần nữa khi hai mặt đã qua "sống" để lấy lên.
- Lấy khỏi chảo là ngừng chín.
- Không có thanh tiến trình mặc định. Có thể bật vòng tròn báo chín trong tùy chọn.

Nấu nhanh nhất cho một miếng hoàn hảo là 14 giây. Chảo đầu game có **2 chỗ**, nên người chơi luôn có một miếng khác để canh. Đó là cái "bận" cơ bản của game.

### 4.2 Xếp burger
Đế bánh → nhân theo thứ tự bất kỳ → nắp bánh. Đậy nắp là xong món.

- Chỉ xét **đúng thành phần**, không xét thứ tự.
- Mỗi lớp rơi xuống có độ nảy nhẹ. Burger cao thì lắc lư khi đi, nhưng không đổ.
- Chưa đậy nắp thì lấy lớp trên cùng ra được. Đậy rồi mà sai thì bỏ thùng rác.

### 4.3 Các món khác
Mỗi trạm đòi hỏi một kiểu chú ý khác nhau, để menu nhiều món thì bận theo cách khác chứ không chỉ bận hơn.

| Món | Thao tác | Tính cách |
|---|---|---|
| **Burger cổ điển** | Nướng, lật, xếp | Cần canh |
| **Cheeseburger** | Đặt phô mai lên thịt khi còn trên chảo, chờ 3 giây cho chảy | Cần canh kỹ hơn, lời hơn |
| **Khoai chiên** | Thả rổ, nhấc rổ sau 12–16 giây, một rổ được 4 phần | Làm trước được, nguội sau 60 giây |
| **Nước ngọt** | Giữ chuột để rót, thả đúng vạch | Nhanh, lời ít |
| **Hot dog** | Lăn xúc xích, không cần lật đúng lúc | Dễ, tha lỗi nhiều |
| **Sữa lắc** | Lắc chuột tới khi đặc | Tốn sức, tip cao |

Món chặng 3–4 dùng lại các thao tác này với quy mô và hình thức lố hơn. Chi tiết viết khi làm tới.

### 4.4 Nêm sốt gia truyền
Đây là **động tác chữ ký** của game, có từ đầu chặng 2.

- Nhìn vào món đã xong và giữ chuột 0,5 giây để nêm.
- Món được nêm tăng một bậc: *Được* → *Hoàn hảo*. Không cứu được món quá lửa, cháy hay sai.
- Máy và nhân viên chỉ làm ra món bậc *Được*. Vì vậy từ giữa game, việc chính của bạn là chạy đi nêm món do dây chuyền làm.

Nhờ quy tắc này, cốt truyện (công thức), tự động hóa và tay nghề người chơi dính vào nhau.

### 4.5 Chất lượng món

| Bậc | Khách trả | Tip | Chuỗi hoàn hảo |
|---|---|---|---|
| **Hoàn hảo** | 100% | 20% | +1 |
| **Được** | 100% | 0 | Giữ nguyên |
| **Quá lửa** | 70% | 0 | Về 0 |
| **Sống, cháy, sai món** | Trả lại, chờ món khác | 0 | Về 0 |

- **Tip nhanh:** thêm 10% nếu giao khi khách còn hơn nửa kiên nhẫn, chỉ áp dụng cho món Hoàn hảo.
- **Chuỗi hoàn hảo:** mỗi món liên tiếp cộng 5% tiền món, tối đa 50%. Khách bỏ về cũng làm mất chuỗi.

**Tiền một món = Giá bán × % khách trả × (1 + tip + chuỗi)**

---

## 5. Khách

### 5.1 Một lượt khách
Vào quán → nhìn giá, thấy đắt quá thì chê rồi đi ra → xếp hàng (tối đa 4 người) → tới quầy và gọi món → chờ → nhận món, đặt tiền lên quầy → ra về.

- Kiên nhẫn **60 giây**, bắt đầu tính từ lúc gọi món. Đang xếp hàng thì kiên nhẫn giảm chậm bằng một phần ba.
- Kiên nhẫn thể hiện qua dáng người: đứng yên → nhịp chân → khoanh tay → đỏ mặt. Bong bóng order đổi màu theo.
- Giới hạn 4 người là cho **một quầy**. Chặng 2 có bàn ngồi, chặng 3 có nhiều quầy, chặng 4 có nhiều cổng. Lượng khách thiết kế luôn phải lọt qua được số chỗ này.
- Khách ra vào suốt giờ mở cửa, có hai lúc đông là trưa và tối. Quán vắng dưới 2 khách thì khách kế tới sớm hơn, nên nấu nhanh thì bán được nhiều hơn.
- Hàng đầy thì khách mới không vào. Mất khách, nhưng không mất chuỗi.
- Tiền nằm trên quầy, bấm để nhặt. Quên nhặt thì cuối ca tự cộng, nên không bao giờ mất.

### 5.2 Loại khách
Mỗi loại đổi **cách chơi**, không chỉ đổi hình.

| Chặng | Khách | Khác biệt |
|---|---|---|
| 1 | **Hàng xóm** | Bình thường |
| 1 | **Người vội** | Kiên nhẫn 35 giây, tip nhanh gấp ba |
| 1 | **Ông Bảy** | Khách quen, ngày nào cũng đến, luôn gọi burger cổ điển. Xem mục 9 |
| 2 | **Đoàn du lịch** | 5 người gọi cùng một món |
| 2 | **Food reviewer** | Chỉ nhận món Hoàn hảo, trả gấp ba |
| 3 | **Người nổi tiếng** | Kéo đám đông chụp hình chắn lối đi. Ném đồ ăn để giải tán |
| 3 | **Robot** | Gọi món bằng mã, phải nhìn bảng tra trên tường |
| 4 | **Người ngoài hành tinh** | Gọi món bằng hình vẽ, lơ lửng nên phải ném món lên |
| 4 | **Chính bạn từ tương lai** | Gọi đúng món bạn sắp nấu xong |

### 5.3 Trông như thế nào
Thân hạt đậu, tay chân rời, chuyển động bằng code. Không gắn xương. Phân biệt bằng màu, tỉ lệ và phụ kiện.

---

## 6. Quản lý

Tất cả diễn ra trong quán, không nhảy sang màn hình riêng.

| Quyết định | Ở đâu |
|---|---|
| Kết sổ, trả nợ, đặt nguyên liệu, mua nâng cấp | Máy tính cũ ở góc bếp |
| Chọn menu và giá | Bảng phấn sau quầy |
| Kê lại bếp (từ chặng 2) | Cầm trực tiếp thiết bị |

### 6.1 Menu
- Đầu game có 2 ô menu, tăng dần tới 6.
- Khách chỉ gọi món có trong menu. Menu ít món thì dễ nấu, menu hợp dự báo thì đông khách hơn.
- Mỗi món có một **tính cách**: nhanh, chậm, làm trước được, cần canh. Chọn menu là chọn ca nấu ngày mai bận kiểu gì.

### 6.2 Giá: cái van điều tiết
Một nút 5 nấc cho cả quán, không đặt riêng từng món **[Đề xuất]**.

| Nấc | Giá | Lượng khách | Khách chê đắt, ở 3 sao | Hợp khi |
|---|---|---|---|---|
| Xả kho | ×0,6 | ×2,4 | 0% | Muốn quán thật đông, chấp nhận lời ít |
| Rẻ | ×0,8 | ×1,5 | 0% | Kéo sao lên, hoặc bếp đang rảnh |
| Thường | ×1 | ×1 | 5% | Giữ sao cao |
| Đắt | ×1,3 | ×1 | 50% | Đang nhiều sao, hoặc khách đông hơn sức nấu |
| Chém | ×1,6 | ×1 | 75% | Ngày lương về, hoặc đổi sao lấy tiền một hai ngày |

Khách chê đắt thì vào quán, lắc đầu, nói "Đắt quá!" rồi đi ra. Ông Bảy không bao giờ chê.

**Số sao của quán** đi từ 1 đến 5, bắt đầu ở 3, và được lưu lại. Mỗi khách để lại một đánh giá:

| Chuyện xảy ra | Khách chấm |
|---|---|
| Chê đắt bỏ về, hoặc đợi lâu quá bỏ về | 1 sao |
| Món Hoàn hảo / Được / Quá tay, giá Thường | 5 / 4 / 2 sao |
| Cùng món đó, giá Đắt / Chém | Bớt 1,5 / 3 sao |
| Cùng món đó, giá Rẻ | Thêm 1 sao |

- Một ngày bình thường kéo số sao đi được nửa đường tới điểm trung bình của ngày đó.
- Thêm một sao thì khách đông gấp rưỡi, và ít người chê đắt hơn 30%. Mất một sao thì ngược lại.
- Hết chỗ nên khách không vào được thì không mất sao.

Vì vậy số sao là thứ **để dành rồi đem tiêu**: bán giá thường để lên sao, tăng giá lúc nhiều sao, rồi hạ xuống trước khi quán vắng. Con bot để "Chém" suốt luôn lời ít hơn để "Thường" suốt, ở cả bốn chặng. Chém một ngày lúc 5 sao thì lời hơn. Để "Đắt" suốt chỉ có lợi ở chặng 1–2, khi khách đông hơn sức nấu.

### 6.3 Nguyên liệu
- Chi phí khoảng 25% giá gốc của món.
- Nút **"Đặt đủ"** tự tính theo menu và dự báo. Người không thích quản lý bấm một nút là xong.
- Đồ thừa hỏng một nửa qua đêm. Từ chặng 2, mua tủ đông thì không hỏng nữa.
- Hết giữa ca: bấm chuông gọi giao gấp, giá gấp ba, 10 giây sau có người ném thùng hàng qua cửa sổ. Không bao giờ bị kẹt vì hết đồ.

### 6.4 Dự báo ngày mai
Mỗi tối, TV trong quán báo một tin. Tin này làm menu và giá không có một đáp án cố định.

| Tin | Tác động |
|---|---|
| Xe buýt du lịch ghé phố | Khách +60%, đi theo đoàn |
| Ngày ăn kiêng | Món có rau bán gấp đôi, món chiên giảm nửa |
| Lương về | Không ai chê đắt, giá nào cũng mua |
| Mưa lớn | Khách −30%, kiên nhẫn +50% |
| Bò tăng giá | Thịt đắt gấp đôi |
| Thanh tra ghé quán | Món Hoàn hảo tip gấp đôi, món hỏng bị phạt |
| Cúp điện | Đồ dùng điện tắt 1 phút giữa ca |
| Không có gì lạ | Khoảng một phần ba số ngày |

Ba ngày đầu luôn là "Không có gì lạ".

### 6.5 Hóa đơn
- Mỗi tối có hóa đơn cố định theo chặng, khoảng 12% thu nhập đầu chặng 1, giảm còn 3–6% ở các chặng sau.
- Tên hóa đơn ngày càng vô lý: tiền điện → phí thở trong khu trung tâm → thuế trọng lực.
- Không đủ tiền thì phần thiếu cộng vào khoản nợ. **Không có thua game.**

---

## 7. Kinh tế

### 7.1 Chỉ có một loại tiền
Tiền mua mọi thứ. Mảnh công thức là phần thưởng cốt truyện, không tiêu được.

### 7.2 Ba con số quyết định thu nhập

**Thu nhập ≈ min(Sức nấu, Lượng khách) × Giá món × Tay nghề − Nguyên liệu − Hóa đơn**

| Con số | Tăng nhờ |
|---|---|
| **Giá món** | Nhánh Menu |
| **Sức nấu** | Nhánh Bếp |
| **Lượng khách** | Nhánh Quán |

Vì có `min`, người chơi luôn có một chỗ nghẽn thấy được: khách xếp hàng dài là thiếu bếp, đứng chơi là thiếu khách.

### 7.3 Nhịp theo chặng
Giá trị là giá burger cơ bản và số khách ở đầu và cuối chặng.

| Chặng | Số ngày | Giá burger | Khách/ngày | Nợ phải trả | Hóa đơn/ngày |
|---|---|---|---|---|---|
| 1 | 9 | $5 → $24 | 9 → 19 | $800 | $5 |
| 2 | 12 | $240 → $1.200 | 22 → 46 | $150.000 | $300 |
| 3 | 13 | $11.600 → $56.000 | 56 → 116 | $20 triệu | $25.000 |
| 4 | 14 | $560.000 → $2,7 triệu | 139 → 288 | $2,5 tỷ | $2,5 triệu |

- Trả xong nợ một chặng thì giá món **×10**, sức nấu và lượng khách ×1,2.
- Số khách chỉ tăng khoảng 30 lần, còn giá tăng hơn 500.000 lần. Quán phải đông mà vẫn nhìn ra từng người.

### 7.4 Chi phí nâng cấp
Mỗi chặng có 14 cấp: 6 cho Menu, 4 cho Bếp, 4 cho Quán. Giá cấp thứ n = giá đầu × hệ số^(n−1).

| Chặng | Menu, giá đầu | Bếp và Quán, giá đầu | Hệ số |
|---|---|---|---|
| 1 | $20 | $15 | 1,7 |
| 2 | $3.000 | $2.500 | 1,75 |
| 3 | $350.000 | $300.000 | 1,8 |
| 4 | $45 triệu | $38 triệu | 1,8 |

Mỗi cấp Menu tăng giá món 30%. Mỗi cấp Bếp hoặc Quán tăng 20%.

### 7.5 Kết quả mô phỏng

| Người chơi | Số ngày | Thời gian | Lâu nhất không mua được gì |
|---|---|---|---|
| Giỏi | 38 | 3,8 giờ | 2 ngày |
| Trung bình | 48 | 4,8 giờ | 2 ngày |
| Yếu | 82 | 8,2 giờ | 5 ngày |

Mô phỏng nằm ở `economy-sim.js`. Nó giả định người chơi luôn mua hợp lý và để giá ở nấc Thường, nên chỉ cho biết nhịp có hợp lý không, **không** chứng minh game vui.

Người chơi yếu bị kéo quá dài, nên cần cơ chế đỡ: từ ngày thứ 12 của một chặng, mỗi ngày chủ nợ **giảm 5% khoản nợ, tối đa 50%**, kèm thư ngày càng nản: "Thôi, trả bao nhiêu cũng được, xin đấy." Cơ chế này chưa có trong mô phỏng.

---

## 8. Nâng cấp

Mua ở máy tính, hiện thành cây ba nhánh. Mỗi cấp là một thứ **nhìn thấy được trong quán**.

### Chặng 1: Quầy burger. Động tác: LẬT

| Cấp | Menu (giá món) | Bếp (sức nấu) | Quán (lượng khách) |
|---|---|---|---|
| 1 | Phô mai → Cheeseburger | Chảo 3 chỗ | Sơn lại biển hiệu |
| 2 | Rau, cà chua | Giày chống trượt (đi nhanh hơn) | Đèn neon |
| 3 | Khoai chiên | Vỉ 6 chỗ | Tờ rơi |
| 4 | Thịt tươi | Xẻng rộng: lật 2 miếng cạnh nhau | Ghế chờ |
| 5 | Nước ngọt, mở ô menu 3 | | |
| 6 | Bánh mì tự nướng | | |

Món vừa mở tự vào menu nếu còn ô trống.

### Chặng 2: Nhà hàng. Động tác: NÉM

Đập tường, có khu bàn ăn. Khách ngồi bàn, nên phải mang món ra xa. Ném món trúng bàn là phục vụ xong.

| Cấp | Menu | Bếp | Quán |
|---|---|---|---|
| 1 | Bacon burger | Khay 4 món | Thêm 4 bàn |
| 2 | Hot dog | Máy chiên tự nhấc rổ | Bảng quảng cáo |
| 3 | Sữa lắc (lắc chuột) | Nhân viên rửa chén, dọn bàn | Nhạc sống |
| 4 | Combo, mở ô menu 4 | Xẻng khổng lồ: lật cả vỉ | Bãi đỗ xe buýt |
| 5 | Tủ đông, thịt ủ | | |
| 6 | Burger ba tầng | | |

### Chặng 3: Tổ hợp ẩm thực. Động tác: BẮN

Thêm tầng, bếp nằm giữa. Súng patty bắn thịt lên vỉ từ xa, vòi cứu hỏa phun sốt để nêm cả dãy món.

| Cấp | Menu | Bếp | Quán |
|---|---|---|---|
| 1 | Burger phát sáng | Súng patty | Tầng 2 |
| 2 | Khoai chiên dài 2 mét | Băng chuyền | Livestream |
| 3 | Tháp burger 10 tầng, ô menu 5 | Vòi sốt cứu hỏa | Cửa khổng lồ |
| 4 | Sữa lắc phản lực | Robot xếp burger | Trực thăng thả khách |
| 5 | Nguyên liệu không rõ nguồn gốc | | |
| 6 | Burger biết nói | | |

### Chặng 4: Siêu công trình. Động tác: HÚT

Quán to hơn thành phố. Găng trọng lực hút cả đống đồ rồi thả đúng chỗ, và bạn điều phối cả nhà máy.

| Cấp | Menu | Bếp | Quán |
|---|---|---|---|
| 1 | Burger không trọng lực | Găng trọng lực | Bãi đáp đĩa bay |
| 2 | Khoai chiên vũ trụ | Vỉ nướng núi lửa | Cổng không gian |
| 3 | Burger hố đen, ô menu 6 | Nhân bản chính mình | Biển hiệu trên Mặt Trăng |
| 4 | Combo đa vũ trụ | Dây chuyền vô tận | Khách từ tương lai |
| 5 | Burger lượng tử | | |
| 6 | Burger nguyên thủy | | |

### Động tác cũ không biến mất
Lật, ném và bắn vẫn dùng được tới cuối, nhưng to hơn: từ lật một miếng tới lật một vỉ rộng như sân bóng. Cái chảo đầu tiên luôn nằm ở chỗ cũ và luôn nấu được.

---

## 9. Cốt truyện

Kể qua thư, lời khách, TV và đồ vật. Không cutscene, không lồng tiếng thật, thoại là tiếng lầm bầm.

| Chặng | Chủ nợ | Mảnh công thức | Chuyện lạ |
|---|---|---|---|
| 1 | **Ngân hàng** | Sốt gia truyền, mở động tác Nêm | Khách ăn xong quay lại xếp hàng ngay |
| 2 | **Tập đoàn** | Gia vị không nhãn | Có người cắm trại trước quán |
| 3 | **Chính phủ** | Nguyên liệu phát sáng | Khách ăn xong lơ lửng vài giây |
| 4 | **Người ngoài hành tinh** | Mảnh cuối | Sự thật về ông nội |

**Sự thật [Đề xuất]:** ông nội không vay tiền. Ông vay *công thức* từ người ngoài hành tinh, và ba chủ nợ kia chỉ mua lại món nợ đó để giành công thức.

**Ông Bảy** đến từ ngày 1 và luôn trả đúng $5 dù giá đã lên bạc triệu. Ông là điểm đứng yên để người chơi thấy mình đã đi xa cỡ nào. Cuối game lộ ra ông là người chứng kiến bản hợp đồng vay.

### Kết thúc
Sau khi trả khoản nợ cuối, chọn một:

- **Trả lại công thức:** tự do. Quán về lại quầy nhỏ, nấu cho Ông Bảy một cái burger $5. Hết game.
- **Giữ công thức:** mở chế độ vô tận, nợ tăng mãi, nâng cấp lặp lại không giới hạn.

Chọn xong vẫn quay lại chọn cái kia được.

---

## 10. Quán lớn dần

| Chặng | Kích thước chơi được | Đặc điểm |
|---|---|---|
| 1 | 6 × 5 m | Một phòng, bếp sau quầy. Mọi thứ cách nhau 2–3 bước |
| 2 | 14 × 10 m | Khu bàn ăn, bắt đầu kê bếp được |
| 3 | 24 × 20 m, 2 tầng | Bếp giữa, băng chuyền, giếng trời |
| 4 | Khoảng 60 m | Có tàu đệm chạy vòng để di chuyển |

- Tường bị đập **trước mắt người chơi**, ngay sau khi trả nợ.
- Kê bếp theo ô vuông 1 m. Kê sai không bị phạt, luôn có nút "về mặc định".
- Quán rộng hơn thì động tác phải với xa hơn, nên ném, bắn và hút xuất hiện đúng lúc quãng đường bắt đầu làm người chơi mệt.

---

## 11. Tự động hóa

1. Tự động hóa **việc vặt trước**: rửa chén, dọn bàn, nhặt tiền.
2. Rồi tới **món đã nấu chán**: khoai chiên, nước ngọt.
3. Máy và nhân viên chỉ ra món bậc *Được*, không tip, không chuỗi.
4. Mỗi thứ có **một kiểu hỏng riêng, dễ hiểu và buồn cười**: robot xếp burger thỉnh thoảng kẹp luôn cái dĩa. Gõ một cái là chạy lại.
5. Không quản lý lương, tâm trạng hay lịch nhân viên.

**Phép thử, từ chặng 3:** nếu người chơi đứng yên cả ca, quán phải kiếm được khoảng 40% so với khi chơi hết mình. Đủ để thấy máy có ích, không đủ để bỏ tay.

---

## 12. Giao diện

- **Trong ca** chỉ có: đồng hồ treo tường, bong bóng order trên đầu khách, số chuỗi, tiền bay lên khi thu. Không có thanh máu hay bản đồ.
- **Order** hiện bằng hình nguyên liệu xếp lớp, không cần đọc chữ.
- **Số lớn** viết gọn: 1,2K, 3,4M, 5,6B.
- **Bảng kết sổ** đếm từng dòng: doanh thu, tip, nguyên liệu, hóa đơn, lãi. Bấm để bỏ qua.
- **Ngôn ngữ:** tiếng Việt và tiếng Anh. Chữ tách khỏi code ngay từ đầu.

### Dễ tiếp cận
Chỉnh FOV, độ nhạy, tắt rung lắc camera, bật vòng báo chín, màu cho người mù màu, đổi phím, tăng kiên nhẫn của khách.

---

## 13. Hình và tiếng

- **Hình:** low-poly hoạt hình, khối tròn, màu phẳng, một bảng màu chung. Đồ ăn rực hơn mọi thứ xung quanh. Mọi model làm bằng script Blender trong `ArtSource`, hình trong UI chụp từ chính các model đó.
- **Tiếng:** tạo bằng script trong `ArtSource`. Bạn thu tiếng thật thì ghi đè file cùng tên trong `Assets/CookingJourney/Audio`. Tiếng xèo đổi theo độ chín, vì đó là thông tin chơi game chứ không chỉ trang trí.
- **Nhạc:** mỗi chặng một bài, đoạn kết một bài riêng. Thêm lớp nhạc cụ khi chuỗi hoàn hảo tăng.

---

## 14. Không làm

Mobile, nhiều người chơi, VR, nhiều chi nhánh, thời tiết thật, trang trí tự do, tâm trạng nhân viên, cây hội thoại, giá riêng từng món, vệ sinh an toàn thực phẩm.

Muốn thêm một thứ vào game thì phải bỏ một thứ khác ra.

---

## 15. Thứ tự làm

| Mốc | Nội dung | Đi tiếp khi |
|---|---|---|
| **M1. Tay** | Khối hộp, 1 phòng, chảo 2 chỗ, burger cổ điển, khách gọi và trả tiền, ca 4 phút | Bạn chơi 3 ca liên tục mà vẫn muốn chơi ca thứ 4 |
| **M2. Vòng lặp** | Kết sổ, menu, giá, nguyên liệu, nâng cấp chặng 1, khoản nợ đầu, lưu game | Có lúc bạn phân vân thật sự khi tiêu tiền |
| **M3. Cú nhảy** | Mảnh công thức, đập tường, động tác Ném, Nêm | Khoảnh khắc sang chặng 2 làm bạn cười hoặc "ồ" |
| **M4. Đẹp** | Burger hoàn chỉnh: model, tiếng thu, hiệu ứng, rồi áp cho cả chặng 1 | Chụp màn hình mà người lạ hiểu đây là game gì |
| **M5+** | Chặng 3, 4, kết thúc | Từng chặng một |

Súng patty của chặng 3 có thể thử sớm bằng khối hộp ngay sau M1, vì đó là thứ bán được game.

**M1 không có:** tiền nguyên liệu, giá, nâng cấp, tip nhanh, khách đặc biệt, âm thanh thật. M1 chỉ trả lời một câu: *lật thịt và phục vụ có vui không?*

---

## 16. Chờ bạn duyệt

| # | Tôi đang chọn | Nếu đổi thì ảnh hưởng |
|---|---|---|
| 1 | Nấu ở mức vừa: tự lật, canh chín, xếp lớp | Toàn bộ mục 4 và M1 |
| 2 | Dài khoảng 5 giờ, có kết thúc | Mục 7 và khối lượng nội dung |
| 3 | Giá chỉnh chung cả quán, 5 nấc | Mục 6.2, phần quản lý sâu hơn |
| 4 | Bốn động tác: Lật, Ném, Bắn, Hút | Mục 8 |
| 5 | Ông nội vay công thức, không vay tiền | Mục 9 |
| 6 | Low-poly hoạt hình | Mục 13, từ M4 |
| 7 | Không bao giờ thua game | Mục 6.5, 7.5 |

---

## 17. Bản đang chơi được

Cả bốn chặng, kết thúc và chế độ vô tận đã có, chạy trong scene `Kitchen`. Model, tiếng, nhạc và giao diện đều đã làm xong một lượt, theo mục 13. Mỗi chặng là hai prefab trong `Prefabs/Acts`: căn nhà (chặng sau đập bỏ) và phần bếp thêm vào (giữ mãi). Bảng này ghi chỗ làm khác các mục trên và lý do. Chơi thử thấy cách cũ hay hơn thì đổi lại.

### Số liệu thật

| Chặng | Nợ phải trả |
|---|---|
| 1 | $800 |
| 2 | $250.000 |
| 3 | $90 triệu |
| 4 | $15 tỷ |
| Vô tận | Gấp 5 mỗi chủ nợ |

Con bot trong `CampaignTests` chơi trọn game trong khoảng 49 / 38 / 32 ngày ở ba mức tay nghề 0,7 / 1,0 / 1,4. Nợ và giá nâng cấp ở chặng 2–4 cao hơn mục 7 vì với số cũ bot xong trong 27 ngày. Ở chặng 3–4, đứng yên cả ca kiếm được khoảng một phần tư so với khi chơi. Bot chỉ kiểm tra nhịp, **không** chứng minh game vui.

### Khác tài liệu

| Mục | Tài liệu | Bản hiện tại | Vì sao |
|---|---|---|---|
| 3 | Giữ Tab xem order | 5 phiếu gấp nhất luôn hiện bên trái | Lúc nướng thịt bạn quay lưng với khách |
| 3 | Thứ đang nhìn có viền sáng | Tâm ngắm to lên và có dòng chữ | Tâm ngắm đủ rõ, và viền sáng tốn thêm một lượt vẽ |
| 3 | Chỉ chuột trái, chuột phải | Thêm giữ **E** để nêm, **Q** để thả đồ xuống đất rồi nhặt lại, phím **1–4** hoặc lăn chuột để đổi công cụ | Có chỗ để tạm khi tay và thớt đều đầy. Từ chặng 3 có nhiều công cụ |
| 3, 10 | Kê bếp bằng R | Bỏ. Bếp tự mở rộng theo chặng, chỗ cũ đứng yên | Tay nhớ chỗ, không phải học lại |
| 4.3 | Phô mai chảy trên chảo | Phô mai là một lớp như rau | Thử nhịp cơ bản trước |
| 4.3 | Khoai: một rổ 4 phần, nguội sau 60 giây | Mỗi chỗ chiên 1 phần, không nguội | Thử nhịp cơ bản trước |
| 4.3 | Giữ chuột rót nước | Bấm để rót, tự chảy, bấm để lấy khi vừa đầy | Dùng chung luật chín với bếp |
| 5.1 | Xếp hàng rồi mới gọi món | Khách tới chỗ trống là gọi món ngay | Thấy hết order để tự sắp thứ tự nấu |
| 5.1 | Bấm nhặt tiền | Tiền tự vào ví, có số bay lên | Bớt một việc vặt |
| 5.1 | Kiên nhẫn qua dáng người | Dáng người, kèm thanh kiên nhẫn và màu viền phiếu | Lúc quay lưng nướng thịt vẫn biết |
| 6.2 | Giá cao chỉ làm ít khách tới | Khách chê đắt bỏ về và quán tụt sao | Trước đây mỗi ngày có số khách cố định, và giá cao không mất gì về sau |
| 6 | Menu và giá ở bảng phấn | Mọi thứ ở máy tính | Một chỗ, đỡ chạy |
| 6.3 | Giao gấp sau 10 giây | Có ngay, giá gấp ba | Đỡ phải chờ |
| 6.4 | Bò tăng giá, thanh tra phạt món hỏng | Mọi nguyên liệu tăng giá, thanh tra không phạt | Gọn luật |
| 10 | Tàu đệm chạy vòng ở chặng 4 | Chưa có. Ném, bắn, hút thay cho việc đi | Chưa rõ có cần không |
| 11 | Máy làm việc vặt trước | Máy làm món luôn, vì không có việc vặt nào | Xem hai dòng về mục 5.1 |
| 12 | Có tiếng Anh | Chỉ tiếng Việt, một phần chữ còn nằm trong code | Tách ra trước khi dịch |
| 12 | Vòng báo chín, màu cho người mù màu, đổi phím | Chưa có. Đã có FOV, độ nhạy, âm lượng, âm lượng nhạc, toàn màn hình, tắt rung, khách kiên nhẫn hơn | Làm sau |

**Chờ bạn:** chơi thử để biết nhịp có vui không, và nghe thử tiếng với nhạc. Claude không nghe được, chỉ đo được độ to, cao độ và chỗ nối vòng lặp.
