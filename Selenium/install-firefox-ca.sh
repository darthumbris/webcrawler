#!/usr/bin/env bash
set -euo pipefail

CA_FILE="/shared-ca/mitmproxy-ca-cert.crt"
SYSTEM_CA_FILE="/usr/local/share/ca-certificates/mitmproxy.crt"
FIREFOX_POLICY_DIR="/usr/lib/firefox/distribution"
FIREFOX_POLICY_FILE="$FIREFOX_POLICY_DIR/policies.json"

for _ in {1..60}; do
    if [[ -s "$CA_FILE" ]]; then
        break
    fi

    sleep 1
done

if [[ ! -s "$CA_FILE" ]]; then
    echo "mitmproxy CA certificate was not found at $CA_FILE" >&2
    exit 1
fi

cp "$CA_FILE" "$SYSTEM_CA_FILE"
update-ca-certificates

mkdir -p "$FIREFOX_POLICY_DIR"
cat > "$FIREFOX_POLICY_FILE" <<EOF
{
  "policies": {
    "Certificates": {
      "Install": ["$SYSTEM_CA_FILE"]
    }
  }
}
EOF

sed -i '/^\[program:selenium-node\]$/,/^\[/ { /^killasgroup=true$/a user=seluser
}' /etc/supervisor/conf.d/selenium.conf

exec /opt/bin/entry_point.sh
