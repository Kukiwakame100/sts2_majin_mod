shader_type canvas_item;

uniform float target_hue = 0.905;
uniform float saturation_scale = 0.42;
uniform float brightness_scale = 0.75;

vec3 rgb_to_hsv(vec3 color) {
    vec4 k = vec4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
    vec4 p = mix(vec4(color.bg, k.wz), vec4(color.gb, k.xy), step(color.b, color.g));
    vec4 q = mix(vec4(p.xyw, color.r), vec4(color.r, p.yzx), step(p.x, color.r));
    float delta = q.x - min(q.w, q.y);
    float epsilon = 1.0e-10;
    return vec3(
        abs(q.z + (q.w - q.y) / (6.0 * delta + epsilon)),
        delta / (q.x + epsilon),
        q.x
    );
}

vec3 hsv_to_rgb(vec3 color) {
    vec4 k = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(color.xxx + k.xyz) * 6.0 - k.www);
    return color.z * mix(k.xxx, clamp(p - k.xxx, 0.0, 1.0), color.y);
}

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
