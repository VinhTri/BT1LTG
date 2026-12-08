# Cube Runner – Bài tập Unity Chương 1

## Thông tin sinh viên
- **Họ tên:** `<Điền họ tên của bạn>`
- **Mã sinh viên:** `<Điền MaSV của bạn>`
- **Lớp:** `<Điền lớp của bạn>`
- **Phiên bản Unity:** `6000.6.12f1` (Unity 6)
- **Package Name:** `com.git.tranvinhtri`

## Mô tả trò chơi & Tính năng đã triển khai
**Cube Runner** là trò chơi 2D góc nhìn từ trên xuống (top-down) gồm 2 scene:
- **`Menu.unity`**: Màn hình khởi đầu với nút **PLAY** chuyển sang màn chơi bằng `SceneManager.LoadScene`.
- **`Level1.unity`**: Người chơi điều khiển **Player** di chuyển trong đấu trường có 4 tường bao (`Box Collider 2D`) để thu thập 6 vật phẩm **Coin** (Prefab tự xoay quanh trục Z bằng `Rotator.cs`).
- **Tính năng nâng cao (Phần B):**
  - Ăn Coin (`OnTriggerEnter2D` + `Is Trigger`) và cập nhật điểm số trên UI (`Score: X / 6`).
  - `Main Camera` đi theo `Player` mượt mà (`CameraFollow.cs`).
  - Hiển thị bảng thông báo **YOU WIN!** và nút **BACK TO MENU** khi thu thập hết Coin.
  - Hỗ trợ điều khiển cảm ứng (4 nút hướng trên màn hình) và nghiêng máy (`Input.acceleration`) cho Android.
  - Ghi log bằng `Debug.Log` khi bắt đầu màn chơi, khi di chuyển và khi ăn Coin để theo dõi trên **Android Studio Logcat**.

## Cách chơi (Điều khiển)
- **Trên PC:** Dùng phím `W / A / S / D` hoặc các phím mũi tên (`Lên / Xuống / Trái / Phải`) để di chuyển.
- **Trên Android:** Dùng 4 nút cảm ứng ở góc dưới bên trái màn hình hoặc nghiêng máy để điều khiển nhân vật.

## Cấu trúc thư mục `Assets/`
- `Assets/Scenes/`: `Menu.unity`, `Level1.unity`
- `Assets/Scripts/`: `PlayerMovement.cs`, `Rotator.cs`, `MenuController.cs`, `GameManager.cs`, `CameraFollow.cs`, `TouchDirectionButton.cs`
- `Assets/Sprites/`: `SquareSprite.png`, `PlayerCube.png`, `CoinCircle.png`
- `Assets/Prefabs/`: `Coin.prefab`

## Ảnh chụp màn hình
*(Chụp màn hình khi chạy game trên máy của bạn và thay thế các đường dẫn bên dưới)*
- **Màn hình Menu & Level1:** `docs/screenshot_game.png`
- **Logcat trên Android Studio:** `docs/screenshot_logcat.png`
- **Đo hiệu năng bằng Unity Profiler (`Window > Analysis > Profiler`):** `docs/screenshot_profiler.png`
  - *Nhận xét Profiler:* *(Ghi 2–3 dòng nhận xét sau khi chụp Profiler, ví dụ: FPS ổn định ở 60 FPS, không có spike CPU/GC bất thường).*

## Link Video Thuyết Minh
- **Video thuyết minh:** `<Dán link YouTube (Public/Unlisted) hoặc Google Drive công khai tại đây>`

## File cài đặt (Releases)
- Bản Windows (`.zip` chứa `.exe`) và bản Android (`.apk`) được đính kèm tại mục **Releases** của repository này.
