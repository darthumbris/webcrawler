from mitmproxy import http
from mitmproxy import ctx

IMAGE_CONTENT_TYPES = (
    "image/",
)

IMAGE_EXTENSIONS = (
    ".png", ".jpg", ".jpeg", ".gif",
    ".webp", ".avif", ".svg", ".ico",
    ".bmp", ".tif", ".tiff"
)

def response(flow: http.HTTPFlow) -> None:
    content_type = flow.response.headers.get("content-type", "").lower()

    if content_type.startswith(IMAGE_CONTENT_TYPES):
        ctx.log.info(f"Blocked image response: {flow.request.pretty_url} ({content_type})")
        flow.response = http.Response.make(
            204,
            b"",
            {
                "Content-Type": "text/plain",
                "Cache-Control": "no-store",
            },
        )

def request(flow: http.HTTPFlow) -> None:
    path = flow.request.path.lower().split("?", 1)[0]

    if path.endswith(IMAGE_EXTENSIONS):
        ctx.log.info(f"Blocked image request: {flow.request.pretty_url}")
        flow.response = http.Response.make(204)