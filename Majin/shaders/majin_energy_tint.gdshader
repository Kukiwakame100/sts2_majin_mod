shader_type canvas_item;

uniform float target_hue = 0.905;
uniform float saturation_scale = 0.42;
uniform float brightness_scale = 0.75;

void fragment() {
    vec4 source = texture(TEXTURE, UV);
    vec3 hsv = rgb_to_hsv(source.rgb);

    if (hsv.y > 0.12) {
        hsv.x = target_hue;
        hsv.y *= saturation_scale;
        hsv.z *= brightness_scale;
    }

    COLOR = vec4(hsv_to_rgb(hsv), source.a) * COLOR;
}
