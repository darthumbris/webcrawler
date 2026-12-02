#!/bin/sh
set -eu

MITMPROXY_HOME="/home/mitmproxy/.mitmproxy"
SOURCE_CERT="$MITMPROXY_HOME/mitmproxy-ca-cert.pem"
SHARED_CERT="/shared-ca/mitmproxy-ca-cert.crt"

mkdir -p "$MITMPROXY_HOME" /shared-ca

if [ ! -f "$SOURCE_CERT" ]; then
	echo "Generating mitmproxy CA certificate..."

	mitmdump \
		--set confdir="$MITMPROXY_HOME" \
		--listen-host 127.0.0.1 \
		--listen-port 0 \
		>/tmp/mitmdump-init.log 2>&1 &
	MITMDUMP_PID=$!

	elapsed=0
	while [ ! -f "$SOURCE_CERT" ] && [ "$elapsed" -lt 30 ]; do
		sleep 1
		elapsed=$((elapsed + 1))
	done

	if kill -0 "$MITMDUMP_PID" 2>/dev/null; then
		kill "$MITMDUMP_PID" 2>/dev/null || true
		wait "$MITMDUMP_PID" 2>/dev/null || true
	fi

	if [ ! -f "$SOURCE_CERT" ]; then
		echo "mitmproxy did not generate the CA certificate." >&2
		cat /tmp/mitmdump-init.log >&2 || true
		exit 1
	fi
fi

cp "$SOURCE_CERT" "$SHARED_CERT"
chmod 0644 "$SHARED_CERT"

echo "mitmproxy CA certificate is ready at $SHARED_CERT"
