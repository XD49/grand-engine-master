# Knocker A image-to-video model comparison v03 (3/4 start still, 480 x 480, 5 s)

RTX 3070 8 GB, 64 GB RAM, ComfyUI 0.21.1 core nodes only. Minutes are wall time per clip (includes model loading).

| move | model | quant | frames | end frame | minutes | peak VRAM MiB |
|---|---|---|---|---|---|---|
| smash | Wan 2.2 TI2V 5B | fp16 | 121 @ 24 fps | no | 5.92 | 7550 |
| smash | Wan 2.2 I2V 14B | fp8_scaled + lightx2v 4-step LoRA | 81 @ 16 fps | no | 11.27 | 7317 |
| smash | LTX-2.3 22B | fp8 (distilled) | 121 @ 24 fps | no | 8.43 | 7893 |
| punch | Wan 2.2 TI2V 5B | fp16 | 121 @ 24 fps | no | 4.09 | 7821 |
| punch | Wan 2.2 I2V 14B | fp8_scaled + lightx2v 4-step LoRA | 81 @ 16 fps | yes | 7.11 | 7772 |
| punch | LTX-2.3 22B | fp8 (distilled) | 121 @ 24 fps | yes | 6.09 | 7673 |
| walk | Wan 2.2 TI2V 5B | fp16 | 121 @ 24 fps | no | 3.59 | 7684 |
| walk | Wan 2.2 I2V 14B | fp8_scaled + lightx2v 4-step LoRA | 81 @ 16 fps | no | 4.34 | 7711 |
| walk | LTX-2.3 22B | fp8 (distilled) | 121 @ 24 fps | no | 5.67 | 7880 |

Total GPU minutes for these clips: 56.5
