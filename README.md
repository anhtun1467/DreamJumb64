# DreamJumb

Game platformer 2D pixel art bằng Unity 6.4 (6000.4.5f1), giao diện tiếng Việt.

- 3 bản đồ, 9 màn chơi có mở khóa tuần tự và đánh giá 3 sao.
- 4 nhân vật có chỉ số và kỹ năng riêng.
- Điều khiển máy tính và điện thoại ngang.

## Chạy project

Clone hoặc tải ZIP, mở thư mục **DreamJumb64** bằng Unity Hub, sau đó mở `Assets/Scenes/Lumen.unity` và bấm Play.

## Điều khiển

- A/D hoặc mũi tên: di chuyển.
- W/S hoặc lên/xuống: leo thang.
- Space: nhảy (giữ để nhảy cao).
- Shift: chạy nhanh.
- E: kỹ năng.
- Escape: tạm dừng.
- Điện thoại: mũi tên hoặc joystick, nút leo, nhảy và kỹ năng độc lập.
- Cài đặt → Tùy chỉnh điều khiển: chọn kiểu, kích thước 80–120%, độ hiện rõ 35–100%; có xem trước.

## Kiểm tra

Mã C# đã biên dịch thành công với Unity 6.4. Kiểm thử độc lập 600 trường hợp hình học nút, vùng an toàn và joystick; chưa kiểm thử toàn bộ Play Mode trên thiết bị thật.

Tên hiển thị DreamJumb thay cho Lumen Caverns. Tên file scene và khóa lưu nội bộ được giữ lại để giảm rủi ro mất tham chiếu.

## Mở rộng màn chơi
- Thêm ba phân đoạn địa hình mỗi màn, với bục, thang, cầu di động và tinh thể; điểm lưu chuyển đến phần giữa màn.
- Bỏ nút CHẠY cảm ứng, giữ Shift trên máy tính.
- Tiến trình mở khóa và sao giữ nguyên; màn đang chơi từ bản cũ bắt đầu lại để tương thích địa hình mới.

## Camera và giao diện responsive
- Nền parallax 3 lớp tái sử dụng tile theo kích thước sprite và vùng nhìn, đối xứng ở mép ghép; luôn có tile bao phủ cả viewport.
- Camera bám mượt, đổi tỷ lệ theo kích thước màn hình; menu và cảm ứng dùng chung phép chuyển đổi Safe Area.
- Chuyển màn fade-in/out, thêm hiệu ứng cổng, tinh thể phát sáng và bào tử chuyển động; không đổi địa hình hoặc tiến trình đã lưu.

## Scene riêng
- Mở Assets/Scenes/UI/Home.unity rồi bấm Play. Tám scene giao diện và chín scene màn chơi được đăng ký trong Build Profiles.
- Scene tạm dừng, cài đặt và kết quả được nạp additive để giữ màn đang chơi. Dữ liệu và camera được giữ xuyên scene.
- Dùng DreamJumb > Register Game Scenes để khôi phục danh sách nếu đã thay đổi Build Profiles.
