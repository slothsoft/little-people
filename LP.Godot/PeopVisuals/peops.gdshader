shader_type canvas_item;

uniform vec4 birb_color : source_color = vec4(0.2, 0.75, 0.8, 1.0);
uniform float color_tolerance = 0.12;

vec3 rgb_to_hsv_custom(vec3 c) {
    vec4 K = vec4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
    vec4 p = mix(vec4(c.bg, K.wz), vec4(c.gb, K.xy), step(c.b, c.g));
    vec4 q = mix(vec4(p.xyw, c.r), vec4(c.r, p.yzx), step(p.x, c.r));

    float d = q.x - min(q.w, q.y);
    float e = 1.0e-10;

    return vec3(
        abs(q.z + (q.w - q.y) / (6.0 * d + e)),
        d / (q.x + e),
        q.x
    );
}

vec3 rgb(float red, float green, float blue) {
    return vec3(red, green, blue) / 255.0;
}

void fragment() {
    vec4 tex = texture(TEXTURE, UV);
	
	vec3 hsv = rgb_to_hsv_custom(tex.rgb);

    // Add the colors that should be replaced here:
	float body_mask = 0.0;
	body_mask = max(body_mask, 1.0 - step(color_tolerance, distance(tex.rgb, rgb(179, 111, 157))));
	body_mask = max(body_mask, 1.0 - step(color_tolerance, distance(tex.rgb, rgb(204, 128, 180))));
	body_mask = max(body_mask, 1.0 - step(color_tolerance, distance(tex.rgb, rgb(153,  96, 135))));
	body_mask = max(body_mask, 1.0 - step(color_tolerance, distance(tex.rgb, rgb(35,  24, 40))));
	
    // Preserve the original brightness and shading.
    float brightness = dot(tex.rgb, vec3(0.299, 0.587, 0.114));
    vec3 tinted = birb_color.rgb * (brightness / 0.55);

    COLOR = vec4(mix(tex.rgb, tinted, body_mask), tex.a);
}