DREAMJUMB - Unity 6.4 / 6000.4.5f1
=====================================
Mở Unity Hub > Add project from disk > chọn thư mục đã giải nén.
Mở Assets/Scenes/Lumen.unity và nhấn Play.
QUAN TRỌNG: Giải nén vào thư mục MỚI, không chép đè bản trước.

MENU TIẾNG VIỆT
Chơi mới → Chọn bản đồ → Chọn màn chơi → Chọn nhân vật → Bắt đầu chơi.
Tiếp tục: khôi phục màn, nhân vật, điểm lưu, máu, điểm và vật phẩm.
Cài đặt: âm lượng, nhạc nền, hiệu ứng, chất lượng đồ họa, FPS và toàn màn hình.
Tạm dừng: tiếp tục, cài đặt, chơi lại, lưu và về menu chính.

BẢN ĐỒ VÀ TIẾN TRÌNH (9 MÀN)
1. Rừng & hầm mỏ: Lối đi rừng rêu / Hầm mỏ hổ phách / Hang ngọc lục bảo
2. Băng & dung nham: Khe núi băng / Tàn tích dung nham / Lò rèn băng lửa
3. Ánh trăng & thành trì: Khu rừng ánh trăng / Thành trì hắc diện / Thánh điện tinh tú
Màn 1 mở sẵn. Hoàn thành toàn bộ các màn trước để mở màn tiếp theo.
Màn đã hoàn thành có thể chơi lại để cải thiện sao.
Tiếp tục sau khi hoàn thành sẽ đưa đến màn chưa hoàn thành đầu tiên.
Dữ liệu cũ được chuyển theo danh tính màn; mỗi màn đã qua trước đây được ghi nhận tối thiểu 1 sao, không tự cấp thành tích 2 hoặc 3 sao.

ĐÁNH GIÁ SAO
★ Hoàn thành màn (bắt buộc).
★ Thu thập tối thiểu 75% tinh thể trong màn.
★ Kết thúc màn với đầy máu.
Nếu thất bại: 0 sao. Lưu kỷ lục sao cao nhất theo từng màn.

ĐIỀU KHIỂN
A/D hoặc trái/phải: di chuyển; Space: nhảy; E: kỹ năng; Escape: tạm dừng.
W / mũi tên lên: leo lên; S / mũi tên xuống: leo xuống.
Đến sát thang và giữ phím; nhả phím để đứng lại trên thang.
Điện thoại: trái/phải, LÊN, XUỐNG, KỸ NĂNG, NHẢY.

NHÂN VẬT
Atlas: lướt nhanh; Bram: khiên; Lyra: nhảy trên không; Nova: lượn.

KIỂM TRA
Mã C# Unity 6.4 biên dịch thành công.
Kiểm thử độc lập CampaignRules: 4608 tổ hợp mở khóa và 15450 điều kiện tính sao.
Kiểm tra tĩnh 9 màn, 48 thang, điểm hồi sinh, khe vực; 80 PNG cùng metadata.
Chưa kiểm thử toàn bộ Play Mode.

NÂNG CẤP ĐIỀU KHIỂN VÀ ĐỒ HỌA
- Nhảy có độ cao biến thiên theo thời gian giữ Space/NHẢY, đệm lệnh nhảy, thời gian ân hạn rời mép vực, giảm tốc mượt.
- Nút cảm ứng đọc đa điểm, có thể vừa di chuyển vừa nhảy/kỹ năng.
- Atlas lướt và dừng khi chạm tường; Bram có vòng khiên; Lyra bật cao; Nova lượn trên không. Kỹ năng có cooldown.
- 14 sprite cho mỗi nhân vật: 4 chạy, 4 leo, 2 đứng, nhảy, rơi, dùng kỹ năng, bị thương.
- 27 background mới (3 lớp cho 9 màn), địa hình đá/rêu, nấm phát sáng, tinh thể và phế tích, hiệu ứng bụi/vệt lướt/ánh sáng.
- Cải thiện camera theo hướng di chuyển và chuyển động mượt.
- 121 ảnh PNG thật; 9 ảnh preview màn đã cập nhật.
- Mã C# đã biên dịch thành công; kiểm thử logic sao/mở khóa vẫn đạt.
- Cần kiểm thử Play Mode các tương tác vật lý và kỹ năng trên thiết bị thực.


DREAMJUMB - BẢN ĐIỀU KHIỂN MỚI
- Menu Cài đặt > Tùy chỉnh điều khiển: mũi tên hoặc joystick, kích thước 80-120%, độ hiện rõ 35-100%, xem trước và khôi phục mặc định.
- Bỏ nút CHẠY cảm ứng và tăng tốc bằng Shift; điều khiển đa điểm vẫn cho phép di chuyển và nhảy/kỹ năng đồng thời.
- Nút được đặt trong vùng an toàn của màn hình và thay đổi trạng thái khi chạm.
- C# đã biên dịch; 600 kiểm thử hình học nút và joystick đạt. Cần thử cảm ứng thực tế trên Android.
